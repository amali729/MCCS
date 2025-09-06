namespace MCCS1.ViewModels
{
    
        public class MotherWithChildrenViewModel
        {
            public int MotherId { get; set; }
            public string FullName { get; set; } = string.Empty;
            public int NumberOfChildren { get; set; }
            public List<ChildSummaryViewModel> Children { get; set; } = new();
        }

        public class ChildSummaryViewModel
        {
            public int ChildId { get; set; }
            public string FullName { get; set; } = string.Empty;
            public int Age { get; set; }
        }

    
}
