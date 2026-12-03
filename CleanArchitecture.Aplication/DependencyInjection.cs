using CleanArchitecture.Domain.Alquileres;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.Aplication
{
    public static class DependencyInjection
    {
        // No entiendo muy bien esta parte. Me puedes hacer un resumen de lo que hace la capa de aplicación y que hace este códgio????
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

            services.AddTransient<PrecioService>();

            return services;
        }
    }
}
