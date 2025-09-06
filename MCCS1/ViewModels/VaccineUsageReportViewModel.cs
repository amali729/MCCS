using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class VaccineUsageReportViewModel
    {
        [Required(ErrorMessage = "حقل 'من تاريخ' مطلوب")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Required(ErrorMessage = "حقل 'إلى تاريخ' مطلوب")]
        [DataType(DataType.Date)]
        [DateGreaterThan("StartDate", ErrorMessage = "تاريخ الانتهاء يجب أن يكون بعد أو يساوي تاريخ البدء")]
        public DateTime? EndDate { get; set; }

        public List<VaccineUsageItem> VaccineUsages { get; set; } = new List<VaccineUsageItem>();
    }

    public class VaccineUsageItem
    {
        public string VaccineName { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "عدد الاستخدام يجب أن يكون رقماً غير سالب")]
        public int UsageCount { get; set; }
    }
}
