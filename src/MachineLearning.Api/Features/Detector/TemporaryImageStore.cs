namespace MachineLearning.Api.Features.Detector;

internal sealed class TemporaryImageStore
{
    private const int CopyBufferSize = 81_920;

    public async Task<TemporaryImage> SaveAsync(
        UploadedImage image,
        CancellationToken cancellationToken)
    {
        var filePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid():n}{image.Extension}");

        await using var file = new FileStream(
            filePath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            CopyBufferSize,
            useAsync: true);

        await image.Content.CopyToAsync(file, cancellationToken);

        return new TemporaryImage(filePath);
    }
}

internal sealed class TemporaryImage(string filePath) : IAsyncDisposable
{
    public string FilePath { get; } = filePath;

    public ValueTask DisposeAsync()
    {
        File.Delete(FilePath);

        return ValueTask.CompletedTask;
    }
}
