using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace MCCS1.ViewModels
{

    public class PrenatalVisitListItem
    {
        public int VisitId { get; set; }
        public DateTime VisitDate { get; set; }
    }

    public class PrenatalVisitDetail
    {
        public DateTime VisitDate { get; set; }
        public int PreviousVisits { get; set; }
        public double? MUAC { get; set; }
        public double? Hemoglobin { get; set; }
        public bool? HighBloodPressure { get; set; }
        public int? PregnancyDurationWeeks { get; set; }
        public int? Tetanus { get; set; }
        public string? DoctorName { get; set; }
        public List<string> Complications { get; set; } = new();
    }

    public class PrenatalGeneralInfo
    {
        public string? TypeOfPregnancy { get; set; }
        public string? DoctorName { get; set; }
        public string? Expected_due_date { get; set; }
    }

    public class PrenatalSectionViewModel
    {
        public int HealthProfileId { get; set; }
        public int PrenatalId { get; set; } // ← Add this

        public PrenatalGeneralInfo GeneralInfo { get; set; } = new();
        public List<PrenatalVisitListItem> VisitList { get; set; } = new();
        public PrenatalVisitDetail? SelectedVisit { get; set; }
    }


}
