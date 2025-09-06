using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using MCCS1.Models;

using System;
using System.Collections.Generic;
namespace MCCS1.ViewModels
{
    public class CreatePostnatalVisitViewModel
    {
        [Required]
        public int BirthId { get; set; }
        public int PostnatalVisitsId { get; set; }

        [Display(Name = "Visit Date")]
        [Required]
        [DataType(DataType.Date)]
        public DateTime VisitDate { get; set; }

        [Display(Name = "Previous Visits")]
        public int PreviousVisits { get; set; }

        [Range(10, 50, ErrorMessage = " must be between 10 and 50.")]

        public double? MUAC { get; set; }

        [Range(5, 20, ErrorMessage = " must be between 5 and 20.")]
        public double? Hemoglobin { get; set; }

        public string? complicationNotes { get; set; }

        public string? interventionNotes { get; set; }

        public string? MotherName { get; set; }

        // Selected IDs
        public List<int>? SelectedComplicationIds { get; set; } = new();
        public List<int>? SelectedInterventionIds { get; set; } = new();

        // Checkbox sources
        public List<Complication>? ComplicationsList { get; set; }
        public List<Intervention>? InterventionsList { get; set; }

        // For displaying existing visits if needed
        public List<PostnatalVisit>? ExistingPostnatalVisits { get; set; }
    }
    //public class CreatePostnatalVisitViewModel
    //{
    //    [Required]
    //    public int BirthId { get; set; }
    //    public int PostnatalVisitsId { get; set; }

    //    [Display(Name = "Visit Date")]
    //    [Required]
    //    [DataType(DataType.Date)]
    //    public DateTime VisitDate { get; set; }

    //    [Display(Name = "Previous Visits")]
    //    public int PreviousVisits { get; set; }

    //    [Range(10, 50)]
    //    public double? MUAC { get; set; }

    //    [Range(5, 20)]
    //    public double? Hemoglobin { get; set; }

    //    public string? MotherName { get; set; }

    //    // Selected IDs
    //    public List<int>? SelectedComplicationIds { get; set; } = new();
    //    public List<int>? SelectedInterventionIds { get; set; } = new();

    //    // Checkbox sources
    //    public List<Complication>? ComplicationsList { get; set; }
    //    public List<Intervention>? InterventionsList { get; set; }

    //    // For displaying existing visits if needed
    //    public List<PostnatalVisit>? ExistingPostnatalVisits { get; set; }
    //}
}



