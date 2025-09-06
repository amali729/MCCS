namespace MCCS1.ViewModels
{
    public class MotherPrenatalViewModel
    {
        public int MotherId { get; set; }
        public string FullName { get; set; } = null!;
        public string? ProfileImage { get; set; }
        public string City { get; set; } = null!;
        public string Country { get; set; } = null!;

        public int PrenatalId { get; set; }
        public string TypeOfPregnancy { get; set; } = null!;
        public string? ExpectedDueDate { get; set; }

        public string? DoctorName { get; set; }
        public int NumberOfVisits { get; set; }
        public int NumberOfComplications { get; set; }
        public int NumberOfInterventions { get; set; }
    }

}
