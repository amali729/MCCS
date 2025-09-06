using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class FeedbackFormViewModel
    {
        [Required]
        [Display(Name = "اعطناء ملاحضاتك")]
        public string Content { get; set; } = string.Empty;
    }
}
