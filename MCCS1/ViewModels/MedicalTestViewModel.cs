using MCCS1.Enums;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class MedicalTestViewModel
    {
        public int MedicalTestId { get; set; }

        [Required(ErrorMessage = "نوع الفحص مطلوب.")]
        public ExaminationType ExaminationType { get; set; }

        [Required(ErrorMessage = "تاريخ الفحص مطلوب.")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "نتيجة الفحص مطلوبة.")]
        [StringLength(200, ErrorMessage = "النتيجة لا يمكن أن تتجاوز 200 حرف.")]
        public string Result { get; set; }

        [Required(ErrorMessage = "وحدة القياس مطلوبة.")]
        [StringLength(50, ErrorMessage = "وحدة القياس لا يمكن أن تتجاوز 50 حرف.")]
        public string MeasuringUnit { get; set; }
    }
}
