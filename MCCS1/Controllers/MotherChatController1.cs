using MCCS1.Services;
using Microsoft.AspNetCore.Mvc;

namespace MCCS1.Controllers
{
    public class MotherChatController1 : Controller
    {
        private readonly GroqService _groqService;
        
        public MotherChatController1()
        {
            _groqService = new GroqService();
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask(string message)
        {
            var reply = await _groqService.AskGroq(message);
            ViewBag.UserMessage = message;
            ViewBag.BotReply = reply;
            return View("Index");
        }
    }

}
