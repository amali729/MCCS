using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MCCS1.Data;

public class UnreadMessagesViewComponent : ViewComponent
{
    private readonly MCCS1Context _context;

    public UnreadMessagesViewComponent(MCCS1Context context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        int? userId = ViewContext.HttpContext.Session.GetInt32("UserId");
        if (userId == null)
        {
            return Content(""); // المستخدم غير مسجل دخول
        }

        int count = await _context.Messages
            .Where(m => m.ReceiverId == userId && !m.IsRead)
            .CountAsync();

        return View(count); // يذهب إلى UnreadMessages/Default.cshtml
    }
}
