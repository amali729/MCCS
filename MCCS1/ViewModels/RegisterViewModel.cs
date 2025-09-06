using Microsoft.AspNetCore.Mvc.Rendering;
using MCCS1.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$", ErrorMessage = "يجب أن يكون الاسم الأول مكوناً من حروف فقط وبحد أدنى 3 حروف.")]
        public string? Fname { get; set; }

        [RegularExpression(@"^[\p{L}]{3,}$", ErrorMessage = "يجب أن يكون الاسم الأوسط مكوناً من حروف فقط وبحد أدنى 3 حروف.")]
        public string? Mname { get; set; }

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$", ErrorMessage = "يجب أن يكون الاسم الأخير مكوناً من حروف فقط وبحد أدنى 3 حروف.")]
        public string? Lname { get; set; }

        [Required]
        public string? Sex { get; set; }


        [Display(Name = "Upload Profile Image")]
        public IFormFile? Image { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "رقم الجوال مطلوب.")]
        [RegularExpression(@"^(77|73|71|70)[0-9]{7}$", ErrorMessage = "يجب أن يكون رقم الجوال مكوناً من 9 أرقام ويبدأ بـ 77 أو 73 أو 71 أو 70.")]
        public int Phone { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "يرجى إدخال بريد إلكتروني صالح.")]
        [RegularExpression(@"^[^\d][\w\.-]+@[a-zA-Z]+\.[a-zA-Z]{2,}$", ErrorMessage = "يجب ألا يبدأ البريد الإلكتروني برقم ويجب أن يكون بصيغة صحيحة (مثال: name@example.com).")]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$", ErrorMessage = "الشارع يجب أن يكون مكوناً من حروف فقط وبحد أدنى 3 حروف.")]
        public string? Street { get; set; } 

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$", ErrorMessage = "المدينة يجب أن تكون مكونة من حروف فقط وبحد أدنى 3 حروف.")]
        public string? City { get; set; }

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$", ErrorMessage = "الدولة يجب أن تكون مكونة من حروف فقط وبحد أدنى 3 حروف.")]
        public string? Country { get; set; }
        [Required]
        public string? State { get; set; } = "Active";



        [Required]
        public int AdminId { get; set; } = 1;  // يمكن جعله مخفي أو افتراضي إذا لم يكن للمستخدم صلاحية اختياره

        [Required]
        public string? UserRule { get; set; } = "Mother"; // مثل: "User", "Admin", "Doctor", إلخ



        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$", ErrorMessage = "اسم المستخدم يجب أن يكون مكوناً من حروف فقط وبحد أدنى 3 حروف.")]

        public string? UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [DataType(DataType.Password)]
        public string? ConfirmPassword { get; set; }
    }
}

