using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MyFruits.Application.Interfaces;
using MyFruits.Application.Mappings;
using MyFruits.Application.Services;

namespace MyFruits.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(CustomerProfile).Assembly);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
