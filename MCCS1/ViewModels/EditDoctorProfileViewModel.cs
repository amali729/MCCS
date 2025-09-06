
namespace MCCS1.ViewModels
{
    public class EditDoctorProfileViewModel
    {
        public int DoctorId { get; set; }
        public int UsersId { get; set; }

        public string Fname { get; set; }
        public string Mname { get; set; }
        public string Lname { get; set; }

        public string Sex { get; set; }
        public int Age { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public int Phone { get; set; }
        public string Email { get; set; }

        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        public int TypeOfDoctorId { get; set; }
    }
}
