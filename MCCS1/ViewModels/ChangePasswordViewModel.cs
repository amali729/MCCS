using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class ChangePasswordViewModel
    {
        public int UsersId { get; set; }




        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور الجديدة اذا كنت تريد تغييرها ")]
        public string NewPassword { get; set; }


        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "كلمتا المرور غير متطابقتين")]
        [Display(Name = "تأكيد كلمة المرور الجديدة")]
        public string ConfirmNewPassword { get; set; }
    }
}
