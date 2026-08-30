using MachineLearning.Api.Domain;
using Xunit;

namespace MachineLearning.Api.Tests.Domain;

public sealed class FaceVerdictTests
{
    private const string MatchLabel = "HandsomePerson";
    private const float MinimumConfidence = 0.9f;

    [Fact]
    public void From_ConfidenceBelowMinimum_IsUnrecognized()
    {
        var verdict = FaceVerdict.From(MatchLabel, 0.42f, MatchLabel, MinimumConfidence);

        Assert.False(verdict.IsRecognized);
        Assert.False(verdict.IsMatch);
        Assert.Equal(FaceVerdict.UnrecognizedLabel, verdict.Label);
        Assert.Equal(0.42f, verdict.Confidence);
    }

    [Fact]
    public void From_MatchingLabelAtMinimumConfidence_IsMatch()
    {
        var verdict = FaceVerdict.From(MatchLabel, MinimumConfidence, MatchLabel, MinimumConfidence);

        Assert.True(verdict.IsRecognized);
        Assert.True(verdict.IsMatch);
        Assert.Equal(MatchLabel, verdict.Label);
    }

    [Fact]
    public void From_MatchingLabelIgnoresCase()
    {
        var verdict = FaceVerdict.From("handsomeperson", 0.95f, MatchLabel, MinimumConfidence);

        Assert.True(verdict.IsMatch);
    }

    [Fact]
    public void From_OtherLabelAboveMinimumConfidence_IsRecognizedMismatch()
    {
        var verdict = FaceVerdict.From("NotMe", 0.97f, MatchLabel, MinimumConfidence);

        Assert.True(verdict.IsRecognized);
        Assert.False(verdict.IsMatch);
        Assert.Equal("NotMe", verdict.Label);
    }

    [Theory]
    [InlineData(-0.01f)]
    [InlineData(1.01f)]
    public void From_ConfidenceOutsideUnitRange_Throws(float confidence)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => FaceVerdict.From(MatchLabel, confidence, MatchLabel, MinimumConfidence));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void From_BlankPredictedLabel_Throws(string predictedLabel)
    {
        Assert.Throws<ArgumentException>(
            () => FaceVerdict.From(predictedLabel, 0.95f, MatchLabel, MinimumConfidence));
    }
}
