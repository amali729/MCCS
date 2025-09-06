using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MCCS1.Middleware
{
    public class WafMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<WafMiddleware> _logger;

        public WafMiddleware(RequestDelegate next, ILogger<WafMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.ToString().ToUpperInvariant();
            var query = context.Request.QueryString.ToString().ToUpperInvariant();
            var method = context.Request.Method;

            string[] blockedPatterns = new[]
            {
                "DROP TABLE", "SELECT *", "--", "'", "\"", "<SCRIPT>", "ALERT(", "1=1",
                "UNION", "XP_CMDSHELL", "DELETE FROM"
            };

            // فحص path و query
            foreach (var pattern in blockedPatterns)
            {
                if (query.Contains(pattern) || path.Contains(pattern))
                {
                    LogBlockedRequest(context, pattern, "Query/Path");
                    await BlockRequestWithHtmlResponse(context);
                    return;
                }
            }

            // فحص body فقط في POST و PUT
            if (method == "POST" || method == "PUT")
            {
                context.Request.EnableBuffering();

                using var reader = new StreamReader(
                    context.Request.Body,
                    encoding: Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    leaveOpen: true);

                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;

                var upperBody = body.ToUpperInvariant();

                foreach (var pattern in blockedPatterns)
                {
                    if (upperBody.Contains(pattern))
                    {
                        LogBlockedRequest(context, pattern, "Body");
                        await BlockRequestWithHtmlResponse(context);
                        return;
                    }
                }
            }

            await _next(context);
        }

        private void LogBlockedRequest(HttpContext context, string pattern, string source)
        {
            _logger.LogWarning("🚨 Blocked suspicious request from IP: {IP} | Path: {Path} | Method: {Method} | Pattern: {Pattern} | Source: {Source}",
                context.Connection.RemoteIpAddress,
                context.Request.Path,
                context.Request.Method,
                pattern,
                source);
        }

        private async Task BlockRequestWithHtmlResponse(HttpContext context)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "waf", "BlockedPage.html");

            context.Response.StatusCode = 403;
            context.Response.ContentType = "text/html";

            var ip = context.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                     ?? context.Connection.RemoteIpAddress?.ToString()
                     ?? "Unknown IP";

            // لو كان محلي نوضح
            if (ip == "::1") ip = "127.0.0.1 (Localhost)";

            if (File.Exists(filePath))
            {
                var htmlContent = await File.ReadAllTextAsync(filePath);
                htmlContent = htmlContent.Replace("{{IP_ADDRESS}}", ip);
                await context.Response.WriteAsync(htmlContent);
            }
            else
            {
                await context.Response.WriteAsync($"🚫 Request blocked by WAF. IP: {ip}");
            }
        }
    }
}