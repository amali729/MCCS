using MCCS1.Models;
namespace MCCS1.ViewModels
{
    public class VaccinationScheduleViewModel
    {
        public string AgeOfCategoryName { get; set; } = null!;
        public List<VaccineWithDoses> Vaccines { get; set; } = new();
    }

    public class VaccineWithDoses
    {
        public string VaccineName { get; set; } = null!;
        public List<string> Doses { get; set; } = new(); // You can also use int DoseNumber if needed
    }

}
