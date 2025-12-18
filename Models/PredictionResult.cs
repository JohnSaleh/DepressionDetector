using Microsoft.ML.Data;

namespace DepressionDetector.Models
{
    public class PredictionResult
    {
        [ColumnName("label")]
        public long[] PredictedLabels { get; set; }
    }
}