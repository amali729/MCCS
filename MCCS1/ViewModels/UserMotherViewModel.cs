using MCCS1.Models;

namespace MCCS1.ViewModels
{
    public class UserMotherViewModel
    {
        // Only selected fields from User1
        // public int Id { get; set; }
        public int UserId { get; set; }
        public string FName { get; set; }
        public string MName { get; set; }
        public string LName { get; set; }
        public int Age { get; set; }
        public string Streate { get; set; }
        public string City { get; set; }
        public int PhoneNumber { get; set; }

        // Only selected fields from Mother
        public int PreviousBirths { get; set; }
        public int NumerOfChildren { get; set; }

    }
}
