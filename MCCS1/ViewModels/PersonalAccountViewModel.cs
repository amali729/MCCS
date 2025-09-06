namespace MCCS1.ViewModels
{
    public class PersonalAccountViewModel
    {
        public int UsersId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Sex { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? ImageUrl { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        // Mother-specific info
        public int MotherId { get; set; }
        public int NumberOfBirths { get; set; }
        public int PreviousBirths { get; set; }
        public string? FormerHealthFacility { get; set; }
    }
}
