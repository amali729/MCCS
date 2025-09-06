using MCCS1.Enums;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class MedicalTestReportViewModel
    {
        [DataType(DataType.Date)]
        [Display(Name = "من تاريخ")]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "إلى تاريخ")]
        public DateTime? EndDate { get; set; }

        [Display(Name = "نوع الفحص")]
        public string? SelectedExaminationType { get; set; } // سيخزن الاسم النصي للـ enum

        // قائمة بأنواع الفحوصات المتاحة لملء القائمة المنسدلة
        public List<string>? AvailableExaminationTypes { get; set; } = new List<string>();


        public int TotalTests { get; set; }
        public Dictionary<ExaminationType, int>? TestCountsByType { get; set; }

        [Display(Name = "اسم التقرير")]
        public string? ReportName { get; set; }
    }
}
