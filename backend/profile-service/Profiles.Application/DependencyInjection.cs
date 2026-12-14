using Microsoft.Extensions.DependencyInjection;
using Profiles.Application.Abstractions.Services;
using Profiles.Application.Services;

namespace Profiles.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { }, typeof(DependencyInjection).Assembly);

        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IReceptionistService, ReceptionistService>();

        return services;
    }
}
