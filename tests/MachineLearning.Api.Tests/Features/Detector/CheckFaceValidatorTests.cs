using MachineLearning.Api.Features.Detector;
using Microsoft.Extensions.Options;
using Xunit;

namespace MachineLearning.Api.Tests.Features.Detector;

public sealed class CheckFaceValidatorTests
{
    private static readonly DetectorOptions Settings = new();

    private readonly CheckFace.Validator _validator = new(Options.Create(Settings));

    [Fact]
    public void Validate_SupportedImage_Succeeds()
    {
        var result = _validator.Validate(CommandFor("face.jpg", "image/jpeg", 2048));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_UnsupportedContentType_Fails()
    {
        var result = _validator.Validate(CommandFor("face.jpg", "application/pdf", 2048));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_UnsupportedExtension_Fails()
    {
        var result = _validator.Validate(CommandFor("face.gif", "image/jpeg", 2048));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyImage_Fails()
    {
        var result = _validator.Validate(CommandFor("face.jpg", "image/jpeg", 0));

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_ImageLargerThanLimit_Fails()
    {
        var result = _validator.Validate(
            CommandFor("face.jpg", "image/jpeg", Settings.MaxImageSizeInBytes + 1));

        Assert.False(result.IsValid);
    }

    private static CheckFace.Command CommandFor(string fileName, string contentType, long sizeInBytes) =>
        new(new UploadedImage(fileName, contentType, sizeInBytes, Stream.Null));
}
