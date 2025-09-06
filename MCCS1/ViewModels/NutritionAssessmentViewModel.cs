namespace MCCS1.ViewModels
{
    public class NutritionAssessment
    {
        public int Id { get; set; }
        public int MotherId { get; set; }

        public string FullName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }

        public decimal Weight { get; set; } // بالكيلوغرام
        public decimal Height { get; set; } // بالسم
        public decimal MUAC { get; set; }   // محيط منتصف الذراع

        public DateTime AssessmentDate { get; set; }
        public string MUACResult { get; set; }
        public string NutritionStatus { get; set; }
        public string Notes { get; set; }
    }

}
