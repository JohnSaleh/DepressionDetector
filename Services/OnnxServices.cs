using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Transforms.Onnx;
using DepressionDetector.Models;
using System.Globalization;

namespace DepressionDetector.Services
{
    public class OnnxService
    {
        private readonly MLContext _mlContext;
        private readonly ITransformer _model;
        private readonly PredictionEngine<ModelInput, PredictionResult> _predictionEngine;

        // Dictionaries to hold the mappings (Text -> Number)
        private Dictionary<string, float> _genderMap = new();
        private Dictionary<string, float> _cityMap = new();
        private Dictionary<string, float> _profMap = new();
        private Dictionary<string, float> _sleepMap = new();
        private Dictionary<string, float> _dietMap = new();
        private Dictionary<string, float> _degreeMap = new();
        private Dictionary<string, float> _suicideMap = new();
        private Dictionary<string, float> _familyMap = new();

        public OnnxService()
        {
            _mlContext = new MLContext();

            // 1. Build the Mappings from the CSV file
            var csvPath = Path.Combine(Environment.CurrentDirectory, "Student Depression Dataset.csv");
            BuildMappingsFromCsv(csvPath);

            // 2. Load the ONNX Model
            var modelPath = Path.Combine(Environment.CurrentDirectory, "web_model.onnx");

            // The pipeline now expects a single "float_input" vector. 
            // We don't need Concatenate or MapValueToKey here anymore because we do it manually.
            var pipeline = _mlContext.Transforms.ApplyOnnxModel(
                modelFile: modelPath,
                outputColumnNames: new[] { "label" },
                inputColumnNames: new[] { "float_input" }
            );

            // Fit on empty data just to compile the pipeline
            var emptyData = _mlContext.Data.LoadFromEnumerable(new List<ModelInput>());
            _model = pipeline.Fit(emptyData);

            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ModelInput, PredictionResult>(_model);
        }

        public int Predict(StudentData input)
        {
            // 3. Convert the User's Form Data (Text) into Numbers (Floats)
            float[] features = new float[16];

            // Note: The order here MUST match the column order you used in previous steps
            features[0] = Map(_genderMap, input.Gender);
            features[1] = input.Age;
            features[2] = Map(_cityMap, input.City);
            features[3] = Map(_profMap, input.Profession);
            features[4] = input.AcademicPressure;
            features[5] = input.WorkPressure;
            features[6] = input.CGPA;
            features[7] = input.StudySatisfaction;
            features[8] = input.JobSatisfaction;
            features[9] = Map(_sleepMap, input.SleepDuration);
            features[10] = Map(_dietMap, input.DietaryHabits);
            features[11] = Map(_degreeMap, input.Degree);
            features[12] = Map(_suicideMap, input.SuicidalThoughts);
            features[13] = input.WorkStudyHours;
            features[14] = input.FinancialStress;
            features[15] = Map(_familyMap, input.FamilyHistory);

            // 4. Run Prediction
            var modelInput = new ModelInput { Features = features };
            var result = _predictionEngine.Predict(modelInput);

            return (int)result.PredictedLabels[0];
        }

        // Helper to convert string to float safely
        private float Map(Dictionary<string, float> map, string key)
        {
            if (string.IsNullOrEmpty(key)) return 0f;
            if (map.TryGetValue(key, out float value)) return value;
            return 0f; // Default if not found (e.g. "Other")
        }

        private void BuildMappingsFromCsv(string path)
        {
            if (!File.Exists(path)) throw new FileNotFoundException("CSV file not found!");

            var lines = File.ReadAllLines(path).Skip(1); // Skip header

            // Helper to get unique values from a specific column index
            HashSet<string> GetUnique(IEnumerable<string> data, int index)
            {
                return data.Select(line => SplitCsvLine(line)[index]).Distinct().ToHashSet();
            }

            // Simple CSV splitter that handles basic commas
            string[] SplitCsvLine(string line) => line.Split(',');

            // Column Indices based on your CSV structure (0 is ID, 1 is Gender, etc.)
            CreateMap(_genderMap, lines, 1);
            CreateMap(_cityMap, lines, 3);
            CreateMap(_profMap, lines, 4);
            CreateMap(_sleepMap, lines, 10);
            CreateMap(_dietMap, lines, 11);
            CreateMap(_degreeMap, lines, 12);
            CreateMap(_suicideMap, lines, 13);
            CreateMap(_familyMap, lines, 16);
        }

        private void CreateMap(Dictionary<string, float> map, IEnumerable<string> lines, int index)
        {
            var uniqueValues = lines.Select(l => l.Split(',')[index].Trim()).Distinct().OrderBy(x => x).ToList();
            for (int i = 0; i < uniqueValues.Count; i++)
            {
                map[uniqueValues[i]] = (float)i; // Assign 0.0, 1.0, 2.0...
            }
        }
    }
}