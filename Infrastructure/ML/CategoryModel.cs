using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ML
{
    public sealed class CategoryModel
    {
        private readonly MLContext _ml = new(0);
        private ITransformer? _model;
        private PredictionEngine<Input, Output>? _engine;

        public sealed class Input
        {
            [LoadColumn(0)] public string Text { get; set; } = "";
            [LoadColumn(1)] public string Category { get; set; } = "";
        }

        public sealed class Output
        {
            [ColumnName("PredictedLabel")] public string PredictedCategory { get; set; } = "";
            public float[]? Score { get; set; }
        }

        public void Train(string csvPath)
        {
            var data = _ml.Data.LoadFromTextFile<Input>(csvPath, hasHeader: true, separatorChar: ',');
            var pipeline =
                _ml.Transforms.Conversion.MapValueToKey("Label", nameof(Input.Category))
                .Append(_ml.Transforms.Text.FeaturizeText("Features", nameof(Input.Text)))
                .Append(_ml.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                .Append(_ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            _model = pipeline.Fit(data);
            _engine = _ml.Model.CreatePredictionEngine<Input, Output>(_model);
        }

        public string Predict(string text)
        {
            if (_engine is null) return "Uncategorized";
            var pred = _engine.Predict(new Input { Text = text });
            return string.IsNullOrWhiteSpace(pred.PredictedCategory) ? "Uncategorized" : pred.PredictedCategory;
        }
    }
}
