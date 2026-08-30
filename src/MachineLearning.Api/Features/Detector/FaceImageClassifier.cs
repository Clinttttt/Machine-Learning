using MachineLearning.Api.Domain;
using Microsoft.Extensions.ML;

namespace MachineLearning.Api.Features.Detector;

internal sealed record FaceClassification(string Label, float Confidence);

internal sealed class FaceImageClassifier(
    PredictionEnginePool<FaceImageInput, FaceImagePrediction> predictionEngines)
{
    public FaceClassification Classify(string imagePath)
    {
        var prediction = predictionEngines.Predict(
            DetectorServices.ModelName,
            new FaceImageInput { ImageSource = imagePath });

        var confidence = prediction.Scores?.DefaultIfEmpty(0f).Max() ?? 0f;

        return new FaceClassification(
            prediction.PredictedLabel ?? FaceVerdict.UnrecognizedLabel,
            Math.Clamp(confidence, 0f, 1f));
    }
}
