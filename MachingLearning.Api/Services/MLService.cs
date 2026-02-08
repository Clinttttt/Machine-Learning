using Microsoft.ML;
using Microsoft.ML.Data;

namespace MachingLearning.Api.Services
{

    public class ModelInput
    {
        [ColumnName("Label"), LoadColumn(0)]
        public string? Label { get; set; }

        [ColumnName("ImageSource"), LoadColumn(1)]
        public string? ImageSource { get; set; }
    }

    public class ModelOutput
    {
        [ColumnName("PredictedLabel")]
        public string? Prediction { get; set; }

        [ColumnName("Score")]
        public float[]? Score { get; set; }
    }

    public class MLService
    {
        private readonly PredictionEngine<ModelInput, ModelOutput> _predictionEngine;

        public MLService(string modelPath)
        {
            var mlContext = new MLContext();
            var mlModel = mlContext.Model.Load(modelPath, out _);
            _predictionEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);
        }

        public (string Label, float Confidence) Predict(string imagePath)
        {
            var input = new ModelInput
            {
                ImageSource = imagePath
            };

            var result = _predictionEngine.Predict(input);
            var maxScore = result.Score?.Max() ?? 0f;

            return (result.Prediction ?? "Unknown", maxScore);
        }
    }
}