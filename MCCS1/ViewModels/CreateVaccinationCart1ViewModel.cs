using Microsoft.AspNetCore.Mvc.Rendering;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MCCS1.ViewModels
{
    public class DoseInputModel
    {
        [Required]
        public int DoseId { get; set; }

        [Required(ErrorMessage = "Dose Name is required.")]
        [StringLength(50, ErrorMessage = "Dose Name cannot exceed 50 characters.")]
        [Display(Name = "Dose Name")]
        public string DoseName { get; set; } = null!;

        [Display(Name = "Date of Dose")]
        [DataType(DataType.Date)]
        public DateTime? DateOfDose { get; set; }

        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBack { get; set; }
    }

    public class CreateVaccinationCart1ViewModel
    {
        [Required(ErrorMessage = "Child is required.")]
        [Display(Name = "Child")]
        public int ChildId { get; set; }

        [Required(ErrorMessage = "Vaccine is required.")]
        [Display(Name = "Vaccine")]
        public int VaccinesId { get; set; }

        [Display(Name = "Doctor")]
        public int? DoctorId { get; set; }

        [Required(ErrorMessage = "Health Profile ID is required.")]
        public int HealthProfileId { get; set; }

        [StringLength(100, ErrorMessage = "Name of Facility cannot exceed 100 characters.")]
        [Display(Name = "Name of Facility")]
        public string? NameOfFacility { get; set; }

        [StringLength(250, ErrorMessage = "Notes cannot exceed 250 characters.")]
        public string? Notes { get; set; }

        [Display(Name = "Selected Doses")]
        [MinLength(1, ErrorMessage = "Please select at least one dose.")]
        public List<int> SelectedDoseIds { get; set; } = new List<int>();

        public List<SelectListItem> ChildrenList { get; set; } = new();
        public List<SelectListItem> VaccinesList { get; set; } = new();
        public List<SelectListItem> DoctorsList { get; set; } = new();
        public List<SelectListItem> DosesList { get; set; } = new();
    }
}
