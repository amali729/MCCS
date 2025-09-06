namespace MCCS1.ViewModels
{
    public class LaboratoryTestViewModel
    {
        public string TestType { get; set; }
        public DateTime Date { get; set; }
        public string Result { get; set; }
        public string MeasuringUnit { get; set; }
        public string LabSpecialistName { get; set; }
    }

    public class LaboratorySectionViewModel
    {
        public int? MotherId { get; set; }

        public int HealthProfileId { get; set; }

        public List<LaboratoryTestViewModel> LabTests { get; set; } = new List<LaboratoryTestViewModel>();
    }

}

