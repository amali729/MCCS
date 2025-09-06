using MCCS1.Data;
using MCCS1.Models;
using MCCS1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly MCCS1Context _context;

        public FeedbackController(MCCS1Context context)
        {
            _context = context;
        }

        // GET: Feedback/Create
        public IActionResult Create()
        {
            return View(new FeedbackFormViewModel());
        }

        // POST: Feedback/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FeedbackFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);


            int? motherId = GetLoggedInMotherId();

            if (motherId == null)
                return Unauthorized();

            var feedback = new Feedback
            {
                Content = model.Content,
                MotherId = motherId.Value,
                DateSent = DateTime.Now
            };

            _context.Feedbacks.Add(feedback);
            _context.SaveChanges();

            return RedirectToAction("FeedbackSent");
        }
        public IActionResult CreateAjax()
        {
            return PartialView("_CreatePartial", new FeedbackFormViewModel());
        }

        public IActionResult FeedbackSent()
        {
            return View(); // Simple thank-you page
        }

        // This is a placeholder method — you must implement it based on your login system
        private int? GetLoggedInMotherId()
        {
            return HttpContext.Session.GetInt32("MotherId");
        }


        public IActionResult AdminIndex(DateTime? startDate, DateTime? endDate, int page = 1)
        {
            const int PageSize = 5;

            var query = _context.Feedbacks
                .Include(f => f.Mother)
                    .ThenInclude(m => m.Users)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(f => f.DateSent >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(f => f.DateSent <= endDate.Value);

            var totalCount = query.Count();
            var totalPages = (int)Math.Ceiling((double)totalCount / PageSize);

            var feedbacks = query
                .OrderByDescending(f => f.DateSent)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(f => new FeedbackAdminViewModel
                {
                    MotherFullName = f.Mother.Users.Fname + " " + f.Mother.Users.Lname,
                    MotherAge = f.Mother.Users.Age,
                    Content = f.Content,
                    DateSent = f.DateSent
                })
                .ToList();

            var viewModel = new FeedbackAdminListViewModel
            {
                Feedbacks = feedbacks,
                StartDate = startDate,
                EndDate = endDate,
                CurrentPage = page,
                TotalPages = totalPages
            };

            return View(viewModel);
        }



    }
}
