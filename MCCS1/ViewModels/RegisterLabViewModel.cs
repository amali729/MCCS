using Microsoft.AspNetCore.Mvc.Rendering;
using MCCS1.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class RegisterLabViewModel
    {
        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$")]
        public string? Fname { get; set; }

        [RegularExpression(@"^[\p{L}]{3,}$")]
        public string? Mname { get; set; }

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$")]
        public string? Lname { get; set; }

        [Required]
        public string? Sex { get; set; }

        [Display(Name = "Profile Image")]
        public IFormFile? Image { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        [RegularExpression(@"^(77|78|73|71|70)[0-9]{7}$")]
        public int Phone { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$")]
        public string? Street { get; set; }

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$")]
        public string? City { get; set; }

        [Required]
        [RegularExpression(@"^[\p{L}]{3,}$")]
        public string? Country { get; set; }

        [Required]
        public string? UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        public string State { get; set; } = "Active";
        public string UserRule { get; set; } = "LabSpecialist";

        public DateOnly Created { get; set; }


    }
}

