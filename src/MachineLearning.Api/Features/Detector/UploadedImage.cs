namespace MachineLearning.Api.Features.Detector;

public sealed record UploadedImage(
    string FileName,
    string? ContentType,
    long SizeInBytes,
    Stream Content)
{
    public string Extension => Path.GetExtension(FileName);
}
