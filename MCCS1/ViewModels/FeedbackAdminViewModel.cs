namespace MCCS1.ViewModels
{
    public class FeedbackAdminViewModel
    {
        // Feedback Data
        public string MotherFullName { get; set; } = string.Empty;
        public int MotherAge { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime DateSent { get; set; }

        // Filter/Search
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // Paging
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
