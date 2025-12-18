using Microsoft.ML.Data;

namespace DepressionDetector.Models
{
    public class StudentData
    {
        // We skip Index 0 because that is the "id" column in the CSV

        [LoadColumn(1)]
        [ColumnName("Gender")]
        public string Gender { get; set; }

        [LoadColumn(2)]
        [ColumnName("Age")]
        public float Age { get; set; }

        [LoadColumn(3)]
        [ColumnName("City")]
        public string City { get; set; }

        [LoadColumn(4)]
        [ColumnName("Profession")]
        public string Profession { get; set; }

        [LoadColumn(5)]
        [ColumnName("Academic Pressure")]
        public float AcademicPressure { get; set; }

        [LoadColumn(6)]
        [ColumnName("Work Pressure")]
        public float WorkPressure { get; set; }

        [LoadColumn(7)]
        [ColumnName("CGPA")]
        public float CGPA { get; set; }

        [LoadColumn(8)]
        [ColumnName("Study Satisfaction")]
        public float StudySatisfaction { get; set; }

        [LoadColumn(9)]
        [ColumnName("Job Satisfaction")]
        public float JobSatisfaction { get; set; }

        [LoadColumn(10)]
        [ColumnName("Sleep Duration")]
        public string SleepDuration { get; set; }

        [LoadColumn(11)]
        [ColumnName("Dietary Habits")]
        public string DietaryHabits { get; set; }

        [LoadColumn(12)]
        [ColumnName("Degree")]
        public string Degree { get; set; }

        [LoadColumn(13)]
        [ColumnName("Have you ever had suicidal thoughts ?")]
        public string SuicidalThoughts { get; set; }

        [LoadColumn(14)]
        [ColumnName("Work/Study Hours")]
        public float WorkStudyHours { get; set; }

        [LoadColumn(15)]
        [ColumnName("Financial Stress")]
        public float FinancialStress { get; set; }

        [LoadColumn(16)]
        [ColumnName("Family History of Mental Illness")]
        public string FamilyHistory { get; set; }
    }
}