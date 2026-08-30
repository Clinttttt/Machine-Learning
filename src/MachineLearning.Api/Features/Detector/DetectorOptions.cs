using System.ComponentModel.DataAnnotations;

namespace MachineLearning.Api.Features.Detector;

public sealed class DetectorOptions
{
    public const string SectionName = "Detector";

    [Required]
    public string ModelPath { get; init; } = Path.Combine("MlModels", "FaceClassifier.zip");

    [Required]
    public string MatchLabel { get; init; } = "HandsomePerson";

    [Range(0f, 1f)]
    public float MinimumConfidence { get; init; } = 0.9f;

    [Range(1, 25 * 1024 * 1024)]
    public long MaxImageSizeInBytes { get; init; } = 5 * 1024 * 1024;

    [MinLength(1)]
    public string[] AllowedContentTypes { get; init; } = ["image/jpeg", "image/png", "image/bmp"];

    [MinLength(1)]
    public string[] AllowedExtensions { get; init; } = [".jpg", ".jpeg", ".png", ".bmp"];

    public bool AllowsContentType(string? contentType) =>
        contentType is not null
        && AllowedContentTypes.Contains(contentType, StringComparer.OrdinalIgnoreCase);

    public bool AllowsExtension(string? fileName) =>
        !string.IsNullOrWhiteSpace(fileName)
        && AllowedExtensions.Contains(Path.GetExtension(fileName), StringComparer.OrdinalIgnoreCase);
}
