namespace MachineLearning.Api.Shared.Extensions;

public static class CorsServices
{
    public const string PolicyName = "Default";

    private const string AllowedOriginsSection = "Cors:AllowedOrigins";

    public static IServiceCollection AddDefaultCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection(AllowedOriginsSection).Get<string[]>() ?? [];

        return services.AddCors(options => options.AddPolicy(PolicyName, policy =>
        {
            if (allowedOrigins.Length == 0)
            {
                policy.AllowAnyOrigin();
            }
            else
            {
                policy.WithOrigins(allowedOrigins).AllowCredentials();
            }

            policy.AllowAnyHeader().AllowAnyMethod();
        }));
    }
}
