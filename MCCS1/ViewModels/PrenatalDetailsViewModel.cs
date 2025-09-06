namespace MCCS1.ViewModels
{
    //public class PrenatalDetailsViewModel
    //{
    //    public int PrenatalId { get; set; }
    //    public int MotherId { get; set; }
    //    public string MotherName { get; set; }
    //    public string TypeOfPregnancy { get; set; }
    //    public string? ExpectedDueDate { get; set; }
    //    public string? DoctorName { get; set; }
    //    public List<InterventionViewModel> Interventions { get; set; } = new();

    //    public List<PrenatalVisitViewModel> Visits { get; set; } = new();
    //}

    //public class PrenatalVisitViewModel
    //{
    //    public int PrenatalVisitsId { get; set; }
    //    public DateTime CurrentDates { get; set; }
    //    public int PreviousVisits { get; set; }
    //    public double? Muac { get; set; }
    //    public double? Hemoglobin { get; set; }
    //    public int? Tetanus { get; set; }
    //    public int? PregnancyDurationWeeks { get; set; }
    //    public bool? HighBloodPressure { get; set; }

    //    public List<ComplicationViewModel> Complications { get; set; } = new();

    //}


    //public class InterventionViewModel
    //{
    //    public int InterventionsId { get; set; }
    //    public string? Reason { get; set; }

    //}
    //public class ComplicationViewModel
    //{
    //    public int ComplicationsId { get; set; }
    //    public string? Reason { get; set; }

    //}

    public class PrenatalDetailsViewModel
    {
        public int PrenatalId { get; set; }
        public int MotherId { get; set; }
        public string MotherName { get; set; }
        public string TypeOfPregnancy { get; set; }
        public string? ExpectedDueDate { get; set; }
        public string? interventionNottes { get; set; }
        public string? DoctorName { get; set; }
        public List<InterventionViewModel> Interventions { get; set; } = new();

        public List<PrenatalVisitViewModel> Visits { get; set; } = new();
    }

    public class PrenatalVisitViewModel
    {
        public int PrenatalVisitsId { get; set; }
        public DateTime CurrentDates { get; set; }
        public int PreviousVisits { get; set; }
        public double? Muac { get; set; }
        public double? Hemoglobin { get; set; }
        public int? Tetanus { get; set; }
        public int? PregnancyDurationWeeks { get; set; }
        public bool? HighBloodPressure { get; set; }
        public string? extraNotes { get; set; }
        public List<ComplicationViewModel> Complications { get; set; } = new();

    }


    public class InterventionViewModel
    {
        public int InterventionsId { get; set; }
        public string? Reason { get; set; }

    }
    public class ComplicationViewModel
    {
        public int ComplicationsId { get; set; }
        public string? Reason { get; set; }

    }

}

