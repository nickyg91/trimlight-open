namespace Trimlight.Api.Endpoints;

public static class EffectEndpoints
{
    extension(WebApplication app)
    {
        public WebApplication MapEffectEndpoints()
        {
            RouteGroupBuilder group = app.MapGroup("/api/effect").WithTags("Effects");
            
            
            
            return app;
        }
    }
}