using System.ComponentModel.DataAnnotations;

namespace MCCS1.Enums
{
    public enum ExaminationType
    {
        [Display(Name = "Blood Test")]
        BloodTest,

        [Display(Name = "Urine Test")]
        UrineTest,

        [Display(Name = "Glucose Test")]
        GlucoseTest,

        [Display(Name = "Hormone Test")]
        HormoneTest,

        [Display(Name = "Vision Test")]
        VisionTest,

        [Display(Name = "Hearing Test")]
        HearingTest
    }

}
