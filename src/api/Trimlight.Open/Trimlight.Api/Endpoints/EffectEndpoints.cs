namespace Trimlight.Api.Endpoints;

public static class EffectEndpoints
{
    extension(WebApplication app)
    {
        public WebApplication MapEffectEndpoints()
        {
            return app;
        }
    }
}