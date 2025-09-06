using MCCS1.Enums;
using System.ComponentModel.DataAnnotations;


    namespace MCCS1.ViewModels
    {
        public class AddMedicalTestViewModel
        {
            public int MedicalTestId { get; set; }

            public int LabSpecialistId { get; set; }

            [Required(ErrorMessage = "يرجى اختيار نوع الفحص.")]

            [Display(Name = "نوع الفحص")]
            public ExaminationType? ExaminationType { get; set; }

            [Required(ErrorMessage = "يرجى إدخال نتيجة الفحص.")]
            public double? Result { get; set; }

            [Required(ErrorMessage = "يرجى إدخال وحدة القياس.")]
            public string? MeasuringUnit { get; set; }

            [Required(ErrorMessage = "يرجى تحديد تاريخ الفحص.")]
            public DateTime Date { get; set; }

            [Required(ErrorMessage = "يرجى إدخال رقم الملف الصحي.")]

            public int HealthProfileId { get; set; }
        }
    }

