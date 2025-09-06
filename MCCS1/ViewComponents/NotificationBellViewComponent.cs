using Microsoft.AspNetCore.Mvc;
using MCCS1.Data;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.ViewComponents
{
    public class NotificationBellViewComponent : ViewComponent
    {
        private readonly MCCS1Context _context;

        public NotificationBellViewComponent(MCCS1Context context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            int? motherId = HttpContext.Session.GetInt32("MotherId");
            int? doctorId = HttpContext.Session.GetInt32("DoctorId");

            int unreadCount = 0;

            if (motherId != null)
            {
                unreadCount = await _context.Notifications
                    .Where(n => n.MotherId == motherId && n.State.ToLower() == "unread")
                    .CountAsync();
            }
            else if (doctorId != null)
            {
                unreadCount = await _context.Notifications
                    .Where(n => n.DoctorId == doctorId && n.State.ToLower() == "unread")
                    .CountAsync();
            }

            return View(unreadCount);
        }
    }
}
