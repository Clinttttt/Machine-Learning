using FluentValidation;
using MachineLearning.Api.Shared.Behaviors;

namespace MachineLearning.Api.Shared.Extensions;

public static class ApplicationServices
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(Program).Assembly;

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        services.AddMediatR(options =>
        {
            options.RegisterServicesFromAssembly(assembly);
            options.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
