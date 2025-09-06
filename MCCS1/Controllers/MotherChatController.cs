using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;

namespace MCCS1.Controllers
{
    [Authorize(Roles = "Mother")]
    public class MotherChatController : Controller
    {
        private readonly IConfiguration _configuration;

        public MotherChatController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Chat() => View();

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] ChatMessage message)
        {
            var apiKey = _configuration["OpenAI:ApiKey"];
            var prompt = message.Message;

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestBody = new
            {
                model = "gpt-3.5-turbo",
                messages = new[] {
                    new { role = "system", content = "أنت مساعد صحي موجه للأمهات." },
                    new { role = "user", content = prompt }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.openai.com/v1/chat/completions", content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                return Json(new { reply = $"حدث خطأ: {response.StatusCode} - {error}" });
            }

            var responseString = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseString);
            var reply = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

            return Json(new { reply });
        }

        public class ChatMessage
        {
            public string Message { get; set; }
        }
    }
}
