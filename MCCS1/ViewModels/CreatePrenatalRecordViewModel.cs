using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class CreatePrenatalRecordViewModel
    {
        public int MotherId { get; set; }

        // Prenatal1 (main pregnancy record)
        [Required]
        public string TypeOfPregnancy { get; set; }

        [Required]
        public DateTime ExpectedDueDate { get; set; }

        [Required]
        public int DoctorId { get; set; }

        // First Prenatal Visit
        [Required]
        public DateTime CurrentDates { get; set; }

        public string PreviousVisits { get; set; }
        public string Muac { get; set; }
        public string Hemoglobin { get; set; }
        public string Tetanus { get; set; }
        public string PregnancyDurationWeeks { get; set; }
        public bool HighBloodPressure { get; set; }

        // Interventions (Related to Prenatal1)
        public List<InterventionInputModel> Interventions { get; set; } = new();

        // Complications (Related to First Prenatal Visit)
        public List<ComplicationInputModel> Complications { get; set; } = new();
    }

    public class InterventionInputModel
    {
        public string Reason { get; set; }
    }

    public class ComplicationInputModel
    {
        public string Reason { get; set; }
    }
}
