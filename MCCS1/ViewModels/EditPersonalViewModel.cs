using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class EditPersonalViewModel
    {
        public int MotherId { get; set; }
        public int UsersId { get; set; }  // ستحتاجها لاحقاً لتحديث Users.Username

        // حقل اسم المستخدم
        [Required]
        [Display(Name = "اسم المستخدم")]
        public string UserName { get; set; }

        // من جدول Users

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "يرجى إدخال بريد إلكتروني صالح.")]
        [RegularExpression(@"^[^\d][\w\.-]+@[a-zA-Z]+\.[a-zA-Z]{2,}$", ErrorMessage = "يجب ألا يبدأ البريد الإلكتروني برقم ويجب أن يكون بصيغة صحيحة (مثال: name@example.com).")]
        public string Email { get; set; }


        
        public string Street { get; set; }
        
        public string? City { get; set; }

        public int Age { get; set; }              // ← اضف هنا
        public string? Country { get; set; }

        [Required(ErrorMessage = "رقم الجوال مطلوب.")]
        [RegularExpression(@"^(77|78|73|71|70)[0-9]{7}$", ErrorMessage = " يجب أن يكون رقم الجوال مكوناً من 9 أرقام ويبدأ بـ 77 أو 73 أو 71 أو أو 70 أو 78.")]
        public int Phone { get; set; }


        // من جدول Mother
        public int NumberOfBirths { get; set; }
        public int PreviousBirths { get; set; }
    }
}
