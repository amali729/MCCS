using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class MotherViewModel
    {
        [Required]
        public int NumberOfBirths { get; set; }

        [Required]
        public int PreviousBirths { get; set; }

        public string? FormerHealthFacility { get; set; }

        public int Users_ID { get; set; } // سيتم تمريره من المستخدم المسجل

        // لا داعي لعرض HealthProfile_ID إذا سيتم توليده تلقائيًا
    }
}
