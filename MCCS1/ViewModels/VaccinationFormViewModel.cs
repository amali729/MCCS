using Microsoft.AspNetCore.Mvc.Rendering;
using MCCS1.Models;

namespace MCCS1.ViewModels
{
    public class VaccinationFormViewModel
    {
        // Basic Info
        public int ChildId { get; set; }
        public string ChildName { get; set; } = string.Empty;
        public int HealthProfileId { get; set; }


        public DateTime DateOfBack { get; set; }
        public DateTime DateOfDose { get; set; }
        public string SelectedDoseName { get; set; } = string.Empty;
        public List<SelectListItem> DoseNamesList { get; set; } = new();



        // New Vaccination Entry
        public int SelectedVaccineId { get; set; }
        public string? Notes { get; set; }
        public int? SelectedDoctorId { get; set; }

        public List<SelectListItem> VaccinesList { get; set; } = new();
        public List<SelectListItem> DoctorsList { get; set; } = new();

        // History
        public List<VaccinationCart1> VaccinationHistory { get; set; } = new();
    }



}