using MCCS1.Models;

namespace MCCS1.ViewModels
{
    public class PostnatalCardViewModel
    {
        public Birth? Birth { get; set; }
        public List<Newborn> Newborns { get; set; } = new();
        public List<PostnatalVisit> PostnatalVisits { get; set; } = new();
    }

}
