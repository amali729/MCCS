namespace MCCS1.ViewModels
{
    public class DoctorAccountViewModel
    {
        public int UsersId { get; set; }
        public string FullName { get; set; }
        public string Sex { get; set; }
        public int Age { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string? ImageUrl { get; set; }
        public int DoctorId { get; set; }
        public string DoctorType { get; set; }
    }

}
