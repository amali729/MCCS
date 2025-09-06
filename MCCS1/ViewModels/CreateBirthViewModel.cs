using Microsoft.AspNetCore.Mvc.Rendering;
using MCCS1.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MCCS1.Models; // Assuming Complication & Intervention are in Models namespace

namespace MCCS1.ViewModels
{
    public class NewbornInputModel
    {
        [Required(ErrorMessage = "Age at birth is required.")]
        [Display(Name = "Age at Birth (in weeks)")]
        [Range(25, 40, ErrorMessage = "Age at Birth should be between 25 and 40 weeks.")]
        public int AgeAtBirth { get; set; }

        [Required(ErrorMessage = "Weight is required.")]
        [Range(0.5, 10, ErrorMessage = "Weight must be between 0.5 and 10 kg.")]
        public double Weights { get; set; }

        [Required(ErrorMessage = "Height is required.")]
        [Range(10, 70, ErrorMessage = "Height must be between 10 and 70 cm.")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Birth result is required.")]
        [StringLength(100, ErrorMessage = "Birth result cannot exceed 100 characters.")]
        public string BirthResult { get; set; }

        [StringLength(100, ErrorMessage = "Nutrition information cannot exceed 100 characters.")]
        public string? Nutrition { get; set; }
    }

    public class CreateBirthViewModel
    {
        // Birth
        [Required(ErrorMessage = "Type of birth is required.")]
        [Display(Name = "Type of Birth")]
        [StringLength(50)]
        public string TypeOfBirth { get; set; }

        [Display(Name = "Folic Acid Given")]
        public bool FolicAcid { get; set; }

        [Required(ErrorMessage = "Result is required.")]
        [StringLength(100)]
        public string Result { get; set; }

        [Required(ErrorMessage = "Place of birth is required.")]
        [StringLength(100)]
        public string PlaceOfBirth { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        // Postnatal Visit
        [Required]
        [Range(0, 100, ErrorMessage = "Previous visits must be between 0 and 100.")]
        [Display(Name = "Previous Visits")]
        public int PreviousVisits { get; set; }

        [Required(ErrorMessage = "Visit date is required.")]
        [Display(Name = "Visit Date")]
        [DataType(DataType.Date)]
        public DateTime CurrentDates { get; set; }

        [Range(10, 50, ErrorMessage = "MUAC must be between 10 and 50 cm.")]
        public double? Muac { get; set; }

        [Range(5, 20, ErrorMessage = "Hemoglobin must be between 5 and 20 g/dL.")]
        public double? Hemoglobin { get; set; }
        public string? complicationNotes { get; set; }

        public string? interventionNotes { get; set; }

        // Newborns
        [MinLength(1, ErrorMessage = "At least one newborn must be added.")]
        public List<NewbornInputModel> Newborns { get; set; } = new();

        // Selections
        [Display(Name = "Complications")]
        public List<int> SelectedComplicationIds { get; set; } = new();

        [Display(Name = "Interventions")]
        public List<int> SelectedInterventionIds { get; set; } = new();

        // For dropdowns / checklists
        public List<Complication> AvailableComplications { get; set; } = new();
        public List<Intervention> AvailableInterventions { get; set; } = new();

        [Required]
        public int MotherId { get; set; }

        public List<string> TypeOfBirthOptions { get; set; } = new();
        public List<string> ResultOptions { get; set; } = new();
        public List<string> NewbornBirthResultOptions { get; set; } = new();
        public List<string> NewbornNutritionOptions { get; set; } = new();
    }
}
