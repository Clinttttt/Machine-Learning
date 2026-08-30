using FluentValidation;
using MachineLearning.Api.Domain;
using MachineLearning.Api.Domain.Common;
using MachineLearning.Api.Shared.Extensions;
using MediatR;
using Microsoft.Extensions.Options;

namespace MachineLearning.Api.Features.Detector;

public static class CheckFace
{
    private const string MatchMessage = "Match confirmed.";
    private const string UnrecognizedMessage = "The face could not be recognized with enough confidence.";
    private static string MismatchMessage(string label) => $"No match. The closest label is {label}.";

    public sealed record Command(UploadedImage Image) : IRequest<Result<Response>>;

    public sealed record Response(
        bool IsMatch,
        string Message,
        float Confidence,
        string DetectedAs);

    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator(IOptions<DetectorOptions> options)
        {
            var settings = options.Value;

            RuleFor(command => command.Image.SizeInBytes)
                .GreaterThan(0)
                .LessThanOrEqualTo(settings.MaxImageSizeInBytes);

            RuleFor(command => command.Image.ContentType)
                .Must(settings.AllowsContentType)
                .WithMessage("The image content type is not supported.");

            RuleFor(command => command.Image.FileName)
                .NotEmpty()
                .Must(settings.AllowsExtension)
                .WithMessage("The image file extension is not supported.");
        }
    }

    internal sealed class Handler(
        FaceImageClassifier classifier,
        TemporaryImageStore imageStore,
        IOptions<DetectorOptions> options)
        : IRequestHandler<Command, Result<Response>>
    {
        public async Task<Result<Response>> Handle(
            Command request,
            CancellationToken cancellationToken)
        {
            var settings = options.Value;

            await using var storedImage = await imageStore.SaveAsync(request.Image, cancellationToken);

            var classification = classifier.Classify(storedImage.FilePath);

            var verdict = FaceVerdict.From(
                classification.Label,
                classification.Confidence,
                settings.MatchLabel,
                settings.MinimumConfidence);

            return Result.Success(ToResponse(verdict));
        }

        private static Response ToResponse(FaceVerdict verdict) => verdict switch
        {
            { IsRecognized: false } =>
                new Response(false, UnrecognizedMessage, verdict.Confidence, verdict.Label),
            { IsMatch: true } =>
                new Response(true, MatchMessage, verdict.Confidence, verdict.Label),
            _ =>
                new Response(
                    false,
                    MismatchMessage(verdict.Label),
                    verdict.Confidence,
                    verdict.Label)
        };
    }

    public static void Map(RouteGroupBuilder group) =>
        group.MapPost("/check", async (
                IFormFile image,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                await using var content = image.OpenReadStream();

                var command = new Command(new UploadedImage(
                    image.FileName,
                    image.ContentType,
                    image.Length,
                    content));

                var result = await sender.Send(command, cancellationToken);

                return result.ToHttpResult();
            })
            .WithName(nameof(CheckFace))
            .WithSummary("Classifies an uploaded face image against the trained model.")
            .DisableAntiforgery()
            .Produces<Response>()
            .ProducesValidationProblem();
}
