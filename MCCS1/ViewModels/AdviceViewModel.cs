using System;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class AdviceViewModel
    {
        [Required(ErrorMessage = "حقل العنوان مطلوب.")]
        [StringLength(100, ErrorMessage = "يجب ألا يزيد العنوان عن 100 حرف.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "حقل المحتوى مطلوب.")]
        [MinLength(20, ErrorMessage = "يجب ألا يقل المحتوى عن 20 حرفًا.")]
        public string Content { get; set; }

        [Display(Name = "الصورة")]
        public string? Images { get; set; } 

        [Required(ErrorMessage = "اختيار التصنيف مطلوب.")]
        [Range(1, int.MaxValue, ErrorMessage = "يرجى اختيار تصنيف صالح.")]
        public int Category { get; set; }
    }
}
