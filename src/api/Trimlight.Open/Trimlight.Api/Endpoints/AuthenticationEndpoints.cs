namespace Trimlight.Api.Endpoints;

public static class AuthenticationEndpoints
{
    extension(WebApplication app)
    {
        public WebApplication MapAccountEndpoints()
        {
            RouteGroupBuilder group = app.MapGroup("/api/account").WithTags("Accounts");

            

            return app;
        }
    }
}