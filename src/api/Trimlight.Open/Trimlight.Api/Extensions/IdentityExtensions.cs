using Microsoft.AspNetCore.Identity;

namespace Trimlight.Api.Extensions;

public static class IdentityExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddPasskeys()
        {
            services.AddIdentityApiEndpoints<IdentityUser>().AddSignInManager().AddDefaultTokenProviders();
            services.AddAuthorization();
            services.Configure<IdentityPasskeyOptions>(options =>
            {
                options.VerifyAttestationStatement = (_) => ValueTask.FromResult(true);
                options.ValidateOrigin = (_) => ValueTask.FromResult(true);
            });
            
            return services;
        }
    }
}