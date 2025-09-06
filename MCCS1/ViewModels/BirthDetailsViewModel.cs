using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class BirthDetailsViewModel
    {
        [Required]
        public int BirthId { get; set; }

        [Required(ErrorMessage = "Type of Birth is required.")]
        [Display(Name = "Type of Birth")]
        [StringLength(50)]
        public string TypeOfBirth { get; set; }

        [Display(Name = "Folic Acid Given")]
        public bool FolicAcid { get; set; }

        [StringLength(100)]
        public string? Result { get; set; }

        [Required(ErrorMessage = "Place of Birth is required.")]
        [Display(Name = "Place of Birth")]
        [StringLength(100)]
        public string PlaceOfBirth { get; set; }

        [Required(ErrorMessage = "Date of Birth is required.")]
        [Display(Name = "Date of Birth")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        public List<NewbornDto> Newborns { get; set; } = new();
        public List<PostnatalVisitDto> PostnatalVisits { get; set; } = new();
    }

    public class NewbornDto
    {
        [Required]
        [Display(Name = "Number of Births")]
        [Range(1, 5, ErrorMessage = "Number of Births must be between 1 and 5.")]
        public int NumberOfBirths { get; set; }

        [Required]
        [Display(Name = "Age at Birth (in weeks)")]
        [Range(25, 40, ErrorMessage = "Age at Birth should be between 25 and 40 weeks.")]
        public int AgeAtBirth { get; set; }

        [Required]
        [Range(0.5, 10.0, ErrorMessage = "Weight must be between 0.5 and 10.0 kg.")]
        public double Weights { get; set; }

        [Required]
        [Range(20, 70, ErrorMessage = "Height must be between 20 and 70 cm.")]
        public double Height { get; set; }

        [Required(ErrorMessage = "Birth Result is required.")]
        [Display(Name = "Birth Result")]
        [StringLength(50)]
        public string BirthResult { get; set; }

        [StringLength(100)]
        public string? Nutrition { get; set; }
    }

    public class PostnatalVisitDto
    {
        [Required]
        [Display(Name = "Visit Date")]
        [DataType(DataType.Date)]
        public DateTime CurrentDates { get; set; }

        [Required]
        [Display(Name = "Previous Visits")]
        [Range(0, 100, ErrorMessage = "Previous Visits must be 0 or more.")]
        public int PreviousVisits { get; set; }

        [Range(10, 50, ErrorMessage = "MUAC must be between 10 and 50 cm.")]
        public double? Muac { get; set; }

        [Range(5, 20, ErrorMessage = "Hemoglobin level must be between 5 and 20 g/dL.")]
        public double? Hemoglobin { get; set; }

        public string? complicationNotes { get; set; }

        public string? interventionNotes { get; set; }


        public int? PostnatalVisitsId { get; set; }

        public List<string> Interventions { get; set; } = new();
        public List<string> Complications { get; set; } = new();
    }
    //public class BirthDetailsViewModel
    //{
    //    [Required]
    //    public int BirthId { get; set; }

    //    [Required(ErrorMessage = "Type of Birth is required.")]
    //    [Display(Name = "Type of Birth")]
    //    [StringLength(50)]
    //    public string TypeOfBirth { get; set; }

    //    [Display(Name = "Folic Acid Given")]
    //    public bool FolicAcid { get; set; }

    //    [StringLength(100)]
    //    public string? Result { get; set; }

    //    [Required(ErrorMessage = "Place of Birth is required.")]
    //    [Display(Name = "Place of Birth")]
    //    [StringLength(100)]
    //    public string PlaceOfBirth { get; set; }

    //    [Required(ErrorMessage = "Date of Birth is required.")]
    //    [Display(Name = "Date of Birth")]
    //    [DataType(DataType.Date)]
    //    public DateTime DateOfBirth { get; set; }

    //    public List<NewbornDto> Newborns { get; set; } = new();
    //    public List<PostnatalVisitDto> PostnatalVisits { get; set; } = new();
    //}

    //public class NewbornDto
    //{
    //    [Required]
    //    [Display(Name = "Number of Births")]
    //    [Range(1, 5, ErrorMessage = "Number of Births must be between 1 and 5.")]
    //    public int NumberOfBirths { get; set; }

    //    [Required]
    //    [Display(Name = "Age at Birth (in weeks)")]
    //    [Range(25, 40, ErrorMessage = "Age at Birth should be between 25 and 40 weeks.")]
    //    public int AgeAtBirth { get; set; }

    //    [Required]
    //    [Range(0.5, 10.0, ErrorMessage = "Weight must be between 0.5 and 10.0 kg.")]
    //    public double Weights { get; set; }

    //    [Required]
    //    [Range(20, 70, ErrorMessage = "Height must be between 20 and 70 cm.")]
    //    public double Height { get; set; }

    //    [Required(ErrorMessage = "Birth Result is required.")]
    //    [Display(Name = "Birth Result")]
    //    [StringLength(50)]
    //    public string BirthResult { get; set; }

    //    [StringLength(100)]
    //    public string? Nutrition { get; set; }
    //}

    //public class PostnatalVisitDto
    //{
    //    [Required]
    //    [Display(Name = "Visit Date")]
    //    [DataType(DataType.Date)]
    //    public DateTime CurrentDates { get; set; }

    //    [Required]
    //    [Display(Name = "Previous Visits")]
    //    [Range(0, 100, ErrorMessage = "Previous Visits must be 0 or more.")]
    //    public int PreviousVisits { get; set; }

    //    [Range(10, 50, ErrorMessage = "MUAC must be between 10 and 50 cm.")]
    //    public double? Muac { get; set; }

    //    [Range(5, 20, ErrorMessage = "Hemoglobin level must be between 5 and 20 g/dL.")]
    //    public double? Hemoglobin { get; set; }

    //    public int? PostnatalVisitsId { get; set; }

    //    public List<string> Interventions { get; set; } = new();
    //    public List<string> Complications { get; set; } = new();
    //}
}
