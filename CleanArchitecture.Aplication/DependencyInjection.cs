using CleanArchitecture.Aplication.Abstractions.Behaviors;
using CleanArchitecture.Aplication.Abstractions.Behaviours;
using CleanArchitecture.Domain.Alquileres;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArchitecture.Aplication
{
    public static class DependencyInjection
    {
        // No entiendo muy bien esta parte. Me puedes hacer un resumen de lo que hace la capa de aplicación y que hace este códgio????
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => 
            { 
                cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly); 
                cfg.AddOpenBehavior(typeof(LogBehavior<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
            services.AddTransient<PrecioService>();

            return services;
        }
    }
}
