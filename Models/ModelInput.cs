using Microsoft.ML.Data;

namespace DepressionDetector.Models
{
    public class ModelInput
    {
        [ColumnName("float_input")]
        [VectorType(16)] // The array length must match the model input size
        public float[] Features { get; set; }
    }
}