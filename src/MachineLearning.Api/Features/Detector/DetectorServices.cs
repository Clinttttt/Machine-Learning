using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.ML;

namespace MachineLearning.Api.Features.Detector;

public static class DetectorServices
{
    internal const string ModelName = "FaceClassifier";

    public static IServiceCollection AddDetector(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var section = configuration.GetSection(DetectorOptions.SectionName);

        services.AddOptions<DetectorOptions>()
            .Bind(section)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var settings = section.Get<DetectorOptions>() ?? new DetectorOptions();

        services.Configure<FormOptions>(options =>
            options.MultipartBodyLengthLimit = settings.MaxImageSizeInBytes);

        services.AddPredictionEnginePool<FaceImageInput, FaceImagePrediction>()
            .FromFile(
                modelName: ModelName,
                filePath: ResolveModelPath(environment, settings.ModelPath),
                watchForChanges: false);

        services.AddSingleton<TemporaryImageStore>();
        services.AddSingleton<FaceImageClassifier>();

        return services;
    }

    private static string ResolveModelPath(IHostEnvironment environment, string modelPath) =>
        Path.IsPathRooted(modelPath)
            ? modelPath
            : Path.Combine(environment.ContentRootPath, modelPath);
}
