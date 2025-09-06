using Microsoft.AspNetCore.Mvc;

namespace MCCS1.Controllers
{
    public class BaseController : Controller
    {
        protected int? GetLoggedInMotherId()
        {
            if (HttpContext.Session.GetInt32("MotherId") is int motherId)
                return motherId;
            return null;
        }
    }
}
