using System.ComponentModel.DataAnnotations;
using MCCS1.Models;

namespace MCCS1.ViewModels
{
    //public class PrenatalVisitInputViewModel
    //{
    //    public int PrenatalVisitsId { get; set; }

    //    [Required(ErrorMessage = "الـ PrenatalId مطلوب")]
    //    public int PrenatalId { get; set; }

    //    [Required(ErrorMessage = "الـ MotherId مطلوب")]
    //    public int MotherId { get; set; }

    //    [Required(ErrorMessage = "تاريخ الزيارة مطلوب")]
    //    public DateTime CurrentDates { get; set; }

    //    //[Required(ErrorMessage = "عدد الزيارات السابقة مطلوب")]
    //    public int PreviousVisits { get; set; }

    //    [Range(0, 50, ErrorMessage = "MUAC يجب أن يكون بين 0 و 50")]
    //    public double? Muac { get; set; }

    //    [Range(0, 20, ErrorMessage = "العدد يجب أن يكون بين 0 و 20")]
    //    public double? Hemoglobin { get; set; }

    //    [Required(ErrorMessage = "التيتانوس مطلوب")]
    //    public int? Tetanus { get; set; }

    //    [Required(ErrorMessage = "مدة الحمل مطلوبة")]
    //    public int? PregnancyDurationWeeks { get; set; }

    //    [Required(ErrorMessage = "الضغط الدموي مطلوب")]
    //    public bool? HighBloodPressure { get; set; }

    //    public List<int> Complications { get; set; } = new();

    //    public List<Complication>? AvailableComplications { get; set; }
    //}

    public class PrenatalVisitInputViewModel
    {
        public int PrenatalVisitsId { get; set; }

        [Required(ErrorMessage = "الـ PrenatalId مطلوب")]
        public int PrenatalId { get; set; }

        [Required(ErrorMessage = "الـ MotherId مطلوب")]
        public int MotherId { get; set; }

        [Required(ErrorMessage = "تاريخ الزيارة مطلوب")]
        public DateTime CurrentDates { get; set; }

        [Required(ErrorMessage = "عدد الزيارات السابقة مطلوب")]
        public int PreviousVisits { get; set; }

        [Range(0, 50, ErrorMessage = "MUAC يجب أن يكون بين 0 و 50")]
        public double? Muac { get; set; }

        [Range(0, 20, ErrorMessage = "العدد يجب أن يكون بين 0 و 20")]
        public double? Hemoglobin { get; set; }

        [Required(ErrorMessage = "التيتانوس مطلوب")]
        public int? Tetanus { get; set; }

        [Required(ErrorMessage = "مدة الحمل مطلوبة")]
        public int? PregnancyDurationWeeks { get; set; }

        [Required(ErrorMessage = "ضغط الدم مطلوب")]
        public bool? HighBloodPressure { get; set; }

        public string? extraNotes { get; set; }

        public List<int> Complications { get; set; } = new();

        public List<Complication>? AvailableComplications { get; set; }
    }


}
