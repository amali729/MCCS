using System.Net;
using System.Net.Mail;

namespace MCCS1
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            try
            {
                var smtpClient = new SmtpClient(_configuration["Email:Smtp:Host"])
                {
                    Port = int.Parse(_configuration["Email:Smtp:Port"]),
                    Credentials = new NetworkCredential(
                        _configuration["Email:Smtp:Username"],
                        _configuration["Email:Smtp:Password"]
                    ),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_configuration["Email:Smtp:From"]),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (Exception ex)
            {
                // سجل الخطأ في اللوق أو اعرضه لتشخيص المشكلة
                throw new Exception("Failed to send email: " + ex.Message, ex);
            }
        }

    }
}
