//namespace MCCS1.Services
//{
//    using System.Net.Http.Headers;
//    using System.Text;
//    using System.Text.Json;

//    public class GroqService
//    {
//        private readonly HttpClient _httpClient;
//        private readonly string _apiKey = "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"; // ضع مفتاحك هنا

//        public GroqService()
//        {
//            _httpClient = new HttpClient();
//            _httpClient.BaseAddress = new Uri("https://api.groq.com/openai/v1/");
//            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
//        }

//        public async Task<string> AskGroq(string userInput)
//        {
//            var request = new
//            {
//                model = "llama3-70b-8192",
//                messages = new[]
//                {
//            new
//            {
//                role = "system",
//                content = @"أنت مساعد ذكي مهمتك تقديم النصائح للأمهات أثناء الحمل وبعد الولادة. يجب أن تكون جميع ردودك باللغة العربية الفصحى فقط، دون استخدام أي كلمات أو حروف أو رموز من لغات أخرى مثل الإنجليزية أو اليابانية أو الفيتنامية. لا تكتب أي شيء بلغة غير العربية. الرد يجب أن يكون واضحًا، مرتبًا، وسهل الفهم للأمهات."
//            },
//            new { role = "user", content = userInput }
//        }
//            };

//            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

//            var response = await _httpClient.PostAsync("chat/completions", content);
//            var responseContent = await response.Content.ReadAsStringAsync();

//            using var doc = JsonDocument.Parse(responseContent);
//            var result = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

//            return result;
//        }

//    }

//}


namespace MCCS1.Services
{
    using System.Net.Http.Headers;
    using System.Text;
    using System.Text.Json;
    using System.Linq;

    public class GroqService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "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"; // ضع مفتاحك هنا

        public GroqService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://api.groq.com/openai/v1/");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<string> AskGroq(string userInput)
        {
            var request = new
            {
                model = "llama3-70b-8192",
                messages = new[]
                {
                    new
                    {
                        role = "system",
                        content = @"أنت مساعد ذكي مهمتك تقديم النصائح للأمهات أثناء الحمل وبعد الولادة. يجب أن تكون جميع ردودك باللغة العربية الفصحى فقط، دون استخدام أي كلمات أو حروف أو رموز من لغات أخرى مثل الإنجليزية أو اليابانية أو الفيتنامية. لا تكتب أي شيء بلغة غير العربية. الرد يجب أن يكون واضحًا، مرتبًا، وسهل الفهم للأمهات."
                    },
                    new { role = "user", content = userInput }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("chat/completions", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseContent);
            var result = doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

            return FilterOnlyArabicSentences(result);
        }

        private string FilterOnlyArabicSentences(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            // تقسيم النص إلى جمل حسب النقاط أو علامات الترقيم
            var sentences = text.Split(new[] { '.', '!', '?', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

            var filteredSentences = sentences.Where(sentence =>
            {
                var trimmed = sentence.Trim();

                // تحقق أن الجملة تحتوي فقط على حروف عربية ومسافات وأرقام وعلامات ترقيم عربية
                return trimmed.All(c =>
                    char.IsWhiteSpace(c) ||
                    (c >= '\u0600' && c <= '\u06FF') ||  // العربية الأساسية
                    (c >= '\u0750' && c <= '\u077F') ||  // العربية الإضافية
                    (c >= '\u08A0' && c <= '\u08FF') ||  // علامات تشكيل وحروف خاصة
                    (c >= '\uFB50' && c <= '\uFDFF') ||  // حروف متصلة عربية
                    (c >= '\uFE70' && c <= '\uFEFF') ||  // علامات تشكيل متقدمة
                    char.IsPunctuation(c) ||
                    char.IsDigit(c)
                );
            });

            return string.Join(". ", filteredSentences) + (filteredSentences.Any() ? "." : "");
        }
    }
}

