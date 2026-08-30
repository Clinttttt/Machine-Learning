using Microsoft.ML.Data;

namespace MachineLearning.Api.Features.Detector;

public sealed class FaceImageInput
{
    [ColumnName("Label")]
    public string? Label { get; init; }

    [ColumnName("ImageSource")]
    public string? ImageSource { get; init; }
}

public sealed class FaceImagePrediction
{
    [ColumnName("PredictedLabel")]
    public string? PredictedLabel { get; set; }

    [ColumnName("Score")]
    public float[]? Scores { get; set; }
}
