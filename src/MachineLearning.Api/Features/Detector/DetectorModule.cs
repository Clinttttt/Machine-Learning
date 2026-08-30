namespace MachineLearning.Api.Features.Detector;

public static class DetectorModule
{
    public static IEndpointRouteBuilder MapDetector(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/detector")
            .WithTags("Detector");

        CheckFace.Map(group);

        return app;
    }
}
