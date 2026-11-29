# Trimlight Open — Design Plan

Status: **planned, not implemented**

Covers: Phase 0 (auth + onboarding) and Phase 1 (custom effects).

---

# Phase 0: Auth & Onboarding (OOBE)

## Context

The backend currently has no authentication. Because the app may be exposed beyond a home
network, all routes require login after setup. First run is a guided onboarding (OOBE).

## Trimlight cloud credentials

- `Program.cs` currently **throws at startup** if `TRIMLIGHT_CLIENT_ID` / `TRIMLIGHT_API_SECRET`
  are missing. Change: boot in an **unconfigured** state instead.
- **Env vars win** when present (existing docker-compose users keep working).
- Otherwise, the user enters client id + secret during OOBE; the backend **validates live**
  by calling `GET .../device/list` with the candidate creds and only persists them if the
  cloud accepts.
- Persisted in the app DB (single-row `app_settings` table) or a JSON file on the data
  volume. Trust boundary = the data volume; no extra crypto ceremony, README one-liner.
- Consequence: every cloud-backed endpoint must return a clean "not configured" error
  (409 + error code → frontend maps to "finish setup"), not a 500.
- Nice-to-have later: reconfigure-credentials screen in settings (same validate-then-save path).

## Users

- `users` table in `TrimlightOpenDbContext`: username + bcrypt password hash
  (`BCrypt.Net-Next`).
- **Auth transport: session cookie** (`Secure`, `HttpOnly`, `SameSite=Strict`). Frontend
  needs zero auth code; 401 → login view. (Rejected: JWT — more moving parts, no benefit
  for a single-host app.)
- **No password recovery in v1** — recovery = reset the database (self-hosted convention,
  note in README).
- **OOBE account creation is a loop**: register → "add another?" → done.
- **Data model: shared, not per-user.** Devices/effects belong to the installation, not the
  account (the Trimlight cloud account itself is shared via one client/secret, so all users
  see the same physical devices anyway). No `user_id` FKs in v1; add later if isolation is
  ever needed.

## OOBE flow

1. Frontend calls `GET /api/setup` on boot.
2. If `credentialsConfigured == false` → **step 1: Trimlight credentials** (validate + persist).
3. If `setupComplete == false` → **step 2: create account(s)** (loop).
4. Otherwise → normal app.

`setupComplete` = credentials OK **and** at least one user exists.

## Phase 0 endpoints

| Endpoint | Auth | Notes |
|---|---|---|
| `GET /api/setup` | public | `{ credentialsConfigured, setupComplete }` |
| `POST /api/auth/setup` | public, only while unconfigured | Validates creds against cloud, persists. |
| `POST /api/auth/register` | public, only while no users | Create account; repeatable during setup. |
| `POST /api/auth/login` / `POST /api/auth/logout` | public / session | |
| everything else | session | |

Hardening (internet exposure): HTTPS required in front of the app; rate limiting on auth
endpoints; `SameSite=Strict` cookies cover CSRF.

---

# Phase 1: Custom Effects API

## Context

The Trimlight cloud API ("v2" docs: <https://trimlight.ledhue.com/api-doc/v2>) manages patterns
under the name **effects**. The official app has a bug where the selected/active effect is
forgotten when opening a device, so the cloud's `currentEffect` in the device detail response
cannot be trusted.

Trimlight cloud effect endpoints (base URL `https://trimlight.ledhue.com/trimlight`):

| Cloud endpoint | Purpose |
|---|---|
| `POST /v1/oauth/resources/device/effect/save` | Save/update an effect on a device (max 60). `id: -1` = new. Returns effect id. |
| `POST /v1/oauth/resources/device/effect/view` | Switch the device to a saved effect by id ("apply"). |
| `POST /v1/oauth/resources/device/effect/delete` | Delete a saved effect by id. |
| `POST /v1/oauth/resources/device/effect/preview` | Push an effect to the device live without saving. **Not used — the frontend renders its own preview.** |

Custom effect payload shape:

```json
{
  "deviceId": "<device-id>",
  "payload": {
    "id": -1,
    "name": "my effect",
    "category": 1,
    "mode": 0,
    "speed": 100,
    "brightness": 100,
    "pixels": [
      { "index": 0, "count": 5, "color": 16711680, "disable": false }
    ]
  }
}
```

- `mode`: custom effect mode, range `[0, 16]` (see docs appendix [5])
- `speed` / `brightness`: `[0, 255]`
- pixel: `index` `[0, 29]`, `count` `[0, 60]`, `color` = decimal RGB (e.g. `0xFF0000` => `16711680`), `disable` bool

## Trust model

- **Active effect: our DB is the source of truth.** It is set only by an apply action
  (`effect/view`). Cloud `currentEffect` is never used to override it.
- **Sync** (`POST /api/device/{id}/sync`) pulls fresh state from the cloud **only when the
  device is online**, and only overwrites switch state / connectivity — never the
  DB-tracked active effect.
- **Effect ids: we store both.** The local DB id is the routing key in our API; the cloud
  effect id is stored alongside for passthrough to Trimlight.

## API surface (initial pass)

### Existing (no changes)

| Endpoint | Behavior |
|---|---|
| `GET /api/device` | Sync-style: cloud device list, upsert unknown devices into DB, return all. |
| `GET /api/device/{id}` | DB read only (no cloud round-trip). `currentEffect` comes from our `device_effect` row. |
| `PUT /api/device/{id}/name` | Cloud `device/update` (name), then DB. |
| `PUT /api/device/{id}/state` | Cloud `device/update` (switch state: off/manual/timer). |

### New — custom effects

| Endpoint | Cloud call | Behavior |
|---|---|---|
| `POST /api/device/{id}/sync` | `device/get` | Refresh device state from cloud, only if online. |
| `GET /api/device/{id}/effects` | — | List custom effects from DB. |
| `POST /api/device/{id}/effects` | `effect/save` (id -1) | Create. Body: `name`, `mode`, `speed`, `brightness`, `pixels[]`. Persists DB row with returned cloud id. |
| `PUT /api/device/{id}/effects/{id}` | `effect/save` (existing cloud id) | Update. |
| `DELETE /api/device/{id}/effects/{id}` | `effect/delete` | Delete, then remove DB row. |
| `POST /api/device/{id}/effects/{id}/apply` | `effect/view` | Switch device to the effect; mark it active in DB. |

**Save does not apply.** After a successful save the UI asks the user whether to apply
(separate call). A saved-but-not-applied effect exists in the cloud but is not running.

## Frontend

- **Preview is browser-only**: a live JS animation of the light string rendered from the same
  `mode` / `speed` / `brightness` / `pixels[]` data. No backend or cloud calls until save/apply.
  (The cloud `effect/preview` endpoint is intentionally unused.)
- "Active" indicator in the UI is driven by the DB-tracked active effect, not the cloud response.

## Out of scope (initial pass)

Color order, IC type, port configuration, built-in effects, combined effects, overlay effects,
schedules (daily/calendar), groups, device datetime, backup/restore, cloud `effect/preview`.

Note: the DB schema already tolerates built-in effects (`built_in_effect_id` on
`device_effect`), so adding them later is API-surface only, no migration.

## Open test items (resolve before/during implementation)

1. **Correct `category` value for custom effects** — docs §12 says `0` = built-in, `1` =
   custom, but §10's "built-in" example confusingly uses `category: 1`. Verify empirically.
2. **Deleting the active effect** — what does the device do if the currently running effect
   is deleted?
3. **Re-saving a running effect** — does `effect/save` on an existing id live-update the
   pattern currently playing on the device?

## Frontend stack & theme (Phase 1)

- **Vue + Nuxt UI** (Tailwind v4, themed via CSS variables).
- **Dark-first theme**: bg `#0B0D12`, surface `#12151C`, hairline borders
  `rgba(255,255,255,0.06)`, text `#E8EAF0` / muted `#8A90A0`, single warm accent
  (e.g. `#FF6B4A`) for actions. LED preview is the hero — rest of UI stays quiet.
- Layout: topbar (device switcher, sync) → preview hero panel → save/apply actions →
  speed/brightness sliders → pixel editor + saved-effects chips (active one badged).
- OOBE is a separate view tree gated by `GET /api/setup`.

## Implementation notes (gaps to fill)

- `EffectEndpoints.MapEffectEndpoints()` is an empty stub — routes go here.
- `IDeviceService.UpdateDeviceEffect` exists but throws `NotImplementedException`; effect CRUD
  methods don't exist yet.
- Integration layer needs: `effect/save`, `effect/view`, `effect/delete` request records on
  `ITrimlightApiClient` (pattern: `SetDeviceNameRequest` / `SetDeviceSwitchStateRequest`).
- DB entities already exist: `DeviceEffectEntity`, `CustomEffectEntity`, `PixelEntity` (+ EF
  configs) — nothing writes to them yet.
- Auth: no auth middleware/wiring exists yet; `users` table + `app_settings` table are new.
- `Program.cs` startup must stop throwing on missing Trimlight creds (unconfigured boot).
