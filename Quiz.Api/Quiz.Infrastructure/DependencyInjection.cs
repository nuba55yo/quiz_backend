using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quiz.Application.Common.Interfaces.Persistence;
using Quiz.Infrastructure.Persistence;
using Quiz.Infrastructure.Repositories;

namespace Quiz.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var cs = configuration.GetConnectionString("QuizDb")
                    ?? throw new InvalidOperationException("Connection string 'QuizDb' not found.");

        services.AddDbContext<QuizDbContext>(opt =>
        {
            opt.UseNpgsql(cs, npgsql =>
            {
                npgsql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
            });

            opt.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

        });

        services.Scan(scan => scan
                 .FromAssemblies(Assembly.GetExecutingAssembly())
                 .AddClasses(classes => classes
                 .Where(t => t.Name.EndsWith("Repository")))
                 .AsImplementedInterfaces()
                 .WithScopedLifetime());


        return services;
    }
}
