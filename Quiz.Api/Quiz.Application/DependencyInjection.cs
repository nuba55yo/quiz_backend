using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Quiz.Application.Behaviors;
using Quiz.Application.Common.Behaviors;

namespace Quiz.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(assembly);
        services.AddValidatorsFromAssembly(assembly);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestResponseLoggingBehavior<,>));


        services.AddMemoryCache();

        return services;
    }
}
