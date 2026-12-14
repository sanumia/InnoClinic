using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Profiles.Application.Abstractions.Repositories;
using Profiles.Application.Abstractions.Security;
using Profiles.Infrastructure.Clients;
using Profiles.Infrastructure.Persistence;
using Profiles.Infrastructure.Repositories;
using Profiles.Infrastructure.Security;

namespace Profiles.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ProfilesDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IReceptionistRepository, ReceptionistRepository>();

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();

        services.AddScoped<IOfficesClient, StubOfficesClient>();
        services.AddScoped<IAppointmentsClient, StubAppointmentsClient>();
        services.AddScoped<IServicesClient, StubServicesClient>();

        return services;
    }
}
