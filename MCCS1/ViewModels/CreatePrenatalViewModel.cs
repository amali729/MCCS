using Microsoft.AspNetCore.Mvc.Rendering;

namespace MCCS1.ViewModels
{
    //public class InterventionItem
    //{
    //    public int Id { get; set; }
    //    public string Reason { get; set; } = string.Empty;
    //    public bool IsSelected { get; set; }
    //}

    //public class CreatePrenatalViewModel
    //{
    //    public int MotherId { get; set; }
    //    public int HealthProfileId { get; set; }

    //    public string MotherFullName { get; set; } = string.Empty;
    //    public string TypeOfPregnancy { get; set; } = string.Empty;
    //    public string? ExpectedDueDate { get; set; }

    //    public int SelectedDoctorId { get; set; }

    //    public List<SelectListItem> Doctors { get; set; } = new();
    //    public List<InterventionItem> AvailableInterventions { get; set; } = new();
    //}

    public class InterventionItem
    {
        public int Id { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    public class CreatePrenatalViewModel
    {
        public int MotherId { get; set; }
        public int HealthProfileId { get; set; }

        public string MotherFullName { get; set; } = string.Empty;
        public string TypeOfPregnancy { get; set; } = string.Empty;
        public string? ExpectedDueDate { get; set; }
        public string? interventionNotes { get; set; }
        public int SelectedDoctorId { get; set; }

        public List<SelectListItem> Doctors { get; set; } = new();
        public List<InterventionItem> AvailableInterventions { get; set; } = new();
    }
}
