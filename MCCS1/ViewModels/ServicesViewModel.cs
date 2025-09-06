using MCCS1.Models;

namespace MCCS1.ViewModels
{
    public class ServicesViewModel
    {
        public int MotherId { get; set; }
        public List<Doctor> Doctors { get; set; }
        public List<Appointment> Appointments { get; set; }

        public Dictionary<int, List<string>> DoctorSchedules { get; set; }
    }

}
