using Microsoft.Extensions.DependencyInjection;
using Trimlight.Application.Services.Devices;
using Trimlight.Application.Services.Interfaces;

namespace Trimlight.Application.Extensions;

public static class ApplicationServicesExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplicationServices()
        {
            services.AddScoped<IDeviceService, DeviceService>();
            return services;
        }
    }
}