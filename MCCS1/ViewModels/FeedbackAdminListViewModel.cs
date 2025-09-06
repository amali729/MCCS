namespace MCCS1.ViewModels
{
    public class FeedbackAdminListViewModel
    {
        public List<FeedbackAdminViewModel> Feedbacks { get; set; } = new();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
