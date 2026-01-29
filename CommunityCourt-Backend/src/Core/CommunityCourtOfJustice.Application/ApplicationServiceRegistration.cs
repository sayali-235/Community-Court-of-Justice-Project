using System.Reflection;
using CommunityCourtOfJustice.API.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityCourtOfJustice.Application {

    public static class ApplicationServiceRegistration {
        public static IServiceCollection AddApplicationServices(this IServiceCollection service) {
            service.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            service.AddAutoMapper(Assembly.GetExecutingAssembly());

            service.AddScoped<FileService>();
            return service;
        }
    }
}
