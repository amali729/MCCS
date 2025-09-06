namespace MCCS1.ViewModels
{
    public class PrenatalSummaryViewModel
    {
        public int PrenatalId { get; set; }
        public string TypeOfPregnancy { get; set; } = null!;
        public string? ExpectedDueDate { get; set; }
        public string DoctorName { get; set; } = null!;
        public int NumberOfVisits { get; set; }
        public int NumberOfComplications { get; set; }
        public int NumberOfInterventions { get; set; }
    }

    public class PrenatalListForMotherViewModel
    {
        public int MotherId { get; set; }
        public string MotherName { get; set; } = null!;
        public List<PrenatalSummaryViewModel> Prenatals { get; set; } = new();
    }

}
