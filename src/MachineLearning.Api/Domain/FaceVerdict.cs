namespace MachineLearning.Api.Domain;

public sealed record FaceVerdict
{
    public const string UnrecognizedLabel = "Unknown";

    private FaceVerdict(bool isMatch, bool isRecognized, string label, float confidence)
    {
        IsMatch = isMatch;
        IsRecognized = isRecognized;
        Label = label;
        Confidence = confidence;
    }

    public bool IsMatch { get; }

    public bool IsRecognized { get; }

    public string Label { get; }

    public float Confidence { get; }

    public static FaceVerdict From(
        string predictedLabel,
        float confidence,
        string matchLabel,
        float minimumConfidence)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(predictedLabel);
        ArgumentException.ThrowIfNullOrWhiteSpace(matchLabel);
        ArgumentOutOfRangeException.ThrowIfNegative(confidence);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(confidence, 1f);

        if (confidence < minimumConfidence)
        {
            return new FaceVerdict(false, false, UnrecognizedLabel, confidence);
        }

        var isMatch = string.Equals(predictedLabel, matchLabel, StringComparison.OrdinalIgnoreCase);

        return new FaceVerdict(isMatch, true, predictedLabel, confidence);
    }
}
