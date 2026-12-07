using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WorkStudyOS.Core.Interfaces;
using WorkStudyOS.Infrastructure.Data;
using WorkStudyOS.Infrastructure.Repositories;

namespace WorkStudyOS.Infrastructure;

/// <summary>
/// Single place that wires Infrastructure into the API.
/// Usage in API Program.cs: builder.Services.AddInfrastructure(builder.Configuration);
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing. See appsettings.json.");

        // Fixed server version (MySQL 8.0.x) so the API can boot without a live
        // DB connection — EF connects lazily on first query. For production you
        // may switch to ServerVersion.AutoDetect(connectionString) instead.
        var serverVersion = new MySqlServerVersion(new Version(8, 0, 33));
        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, serverVersion));

        services.AddScoped<ISubjectRepository, SubjectRepository>();
        services.AddScoped<IAssessmentRepository, AssessmentRepository>();
        services.AddScoped<IAvailabilityRepository, AvailabilityRepository>();
        services.AddScoped<IStudySessionRepository, StudySessionRepository>();
        services.AddScoped<IProgressRepository, ProgressRepository>();

        return services;
    }
}
