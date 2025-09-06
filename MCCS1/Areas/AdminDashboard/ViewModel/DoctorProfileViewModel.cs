namespace MCCS1.Areas.AdminDashboard.ViewModel
{
    public class DoctorProfileViewModel
    {
        public int DoctorId { get; set; }

        // From User
        public string Fname { get; set; }
        public string Mname { get; set; }
        public string Lname { get; set; }
        public string Sex { get; set; }
        public int Age { get; set; }
        public string? Images { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }

        // From Doctor
        public int TypeOfDoctorId { get; set; }
        public string? TypeOfDoctorName { get; set; }

        public int UsersId { get; set; }
    }

}
