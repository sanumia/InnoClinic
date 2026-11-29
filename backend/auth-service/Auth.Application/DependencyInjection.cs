using Auth.Application.Common.Behaviors;
using Auth.Application.Email;
using Auth.Application.Email.Abstractions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddValidatorsFromAssembly(assembly);
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddAutoMapper(cfg => cfg.AddMaps(assembly));
        services.AddScoped<AccountEmailFlow, UserAccountEmailFlow>();
        services.AddScoped<UserAccountEmailFlow>();

        return services;
    }
}
