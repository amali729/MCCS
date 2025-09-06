using Microsoft.AspNetCore.Mvc.Rendering;

namespace MCCS1.ViewModels
{
    //public class DoctorLabViewModel
    //{
    //    public int? SelectedMotherId { get; set; }
    //    public List<SelectListItem> Mothers { get; set; } = new();
    //    public LaboratorySectionViewModel? LaboratoryData { get; set; }


    //}
    public class DoctorLabViewModel
    {
        public int? SelectedMotherId { get; set; }
        public List<SelectListItem> Mothers { get; set; } = new();
        public LaboratorySectionViewModel? LaboratoryData { get; set; }

        public List<string> AllTestTypes { get; set; } = new();
    }

}
