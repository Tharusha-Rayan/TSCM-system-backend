//using SendGrid.Helpers.Mail;
//using SendGrid;

//namespace paymentManager.Services
//{
//    public interface IEmailService
//    {
//        Task SendSetPasswordEmail(string recipientEmail, string setPasswordLink);
//    }

//    // Basic placeholder implementation
//    public class ConsoleEmailService : IEmailService
//    {
//        public Task SendSetPasswordEmail(string recipientEmail, string setPasswordLink)
//        {
//            Console.WriteLine($"--- EMAIL SIMULATION ---");
//            Console.WriteLine($"To: {recipientEmail}");
//            Console.WriteLine($"Subject: Set Your Password for Tea Factory Management System");
//            Console.WriteLine($"Body: Please click the following link to set your password: {setPasswordLink}");
//            Console.WriteLine($"------------------------");
//            return Task.CompletedTask;
//        }
//    }
//}

using SendGrid;
using SendGrid.Helpers.Mail;
using paymentManager.Models;
namespace paymentManager.Services
{
    public class SendGridEmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public SendGridEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        //public async Task SendSetPasswordEmail(string recipientEmail, string setPasswordLink)
        //{
        //    var apiKey = _configuration["SendGrid:ApiKey"];
        //    var fromEmail = _configuration["SendGrid:FromEmail"];
        //    var fromName = _configuration["SendGrid:FromName"];

        //    var client = new SendGridClient(apiKey);
        //    var from = new EmailAddress(fromEmail, fromName);
        //    var to = new EmailAddress(recipientEmail);
        //    var subject = "Set Your Password - Tea Factory Management System";

        //    var htmlContent = $"<h4>Set Your Password</h4>" +
        //                      $"<p>Please click the following link to set your password:</p>" +
        //                      $"<p><a href='{setPasswordLink}'>Set Password</a></p>";

        //    var msg = MailHelper.CreateSingleEmail(from, to, subject, "", htmlContent);

        //    var response = await client.SendEmailAsync(msg);

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        // Log the error if sending failed
        //        Console.WriteLine($"Failed to send email with SendGrid. Status: {response.StatusCode}");
        //    }
        //}

        public async Task SendWelcomeEmailAsync(string recipientEmail, string setPasswordLink)
        {
            var subject = "Welcome to the Tea Factory Management System";
            var htmlContent = $@"
                <div style='font-family: Arial, sans-serif;'>
                    <h2>Welcome!</h2>
                    <p>An account has been created for you by an administrator.</p>
                    <p><strong>Your Username is:</strong> {recipientEmail}</p>
                    <p>Please click the button below to set your password and log in for the first time.</p>
                    <a href='{setPasswordLink}' style='background-color: #28a745; color: white; padding: 15px 25px; text-decoration: none; display: inline-block; border-radius: 5px;'>Set Your Password</a>
                    <hr>
                    <p style='font-size: 0.9em; color: #777;'>For security, this link will expire in 24 hours.</p>
                </div>";

            await SendEmailAsync(recipientEmail, subject, htmlContent);
        }

        // 2. FORGOT PASSWORD EMAIL for users
        public async Task SendPasswordResetLinkAsync(string recipientEmail, string setPasswordLink)
        {
            var subject = "Your Password Reset Request";
            var htmlContent = $@"
                <div style='font-family: Arial, sans-serif;'>
                    <h2>Password Reset Request</h2>
                    <p>We received a request to reset the password for your account.</p>
                    <p>Click the button below to choose a new password. If you didn't make this request, you can safely ignore this email.</p>
                    <a href='{setPasswordLink}' style='background-color: #007bff; color: white; padding: 15px 25px; text-decoration: none; display: inline-block; border-radius: 5px;'>Reset Your Password</a>
                    <hr>
                    <p style='font-size: 0.9em; color: #777;'>For security, this link will expire in 24 hours.</p>
                </div>";

            await SendEmailAsync(recipientEmail, subject, htmlContent);
        }

        // 3. ADMIN-INITIATED RESET EMAIL
        public async Task SendAdminInitiatedPasswordResetAsync(string recipientEmail, string setPasswordLink)
        {
            var subject = "Your Password Has Been Reset by an Administrator";
            var htmlContent = $@"
                <div style='font-family: Arial, sans-serif;'>
                    <h2>Administrator Action: Password Reset</h2>
                    <p>An administrator has reset the password for your account.</p>
                    <p>You must use the link below to set a new password before you can log in again.</p>
                    <a href='{setPasswordLink}' style='background-color: #ffc107; color: #333; padding: 15px 25px; text-decoration: none; display: inline-block; border-radius: 5px;'>Set Your New Password</a>
                    <hr>
                    <p style='font-size: 0.9em; color: #777;'>For security, this link will expire in 24 hours.</p>
                </div>";

            await SendEmailAsync(recipientEmail, subject, htmlContent);
        }

        // Private helper method to send any email
        private async Task SendEmailAsync(string recipientEmail, string subject, string htmlContent)
        {
            var apiKey = _configuration["SendGrid:ApiKey"];
            var fromEmail = _configuration["SendGrid:FromEmail"];
            var fromName = _configuration["SendGrid:FromName"];

            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(fromEmail, fromName);
            var to = new EmailAddress(recipientEmail);
            var msg = MailHelper.CreateSingleEmail(from, to, subject, "", htmlContent);

            var response = await client.SendEmailAsync(msg);

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Failed to send email with SendGrid. Status: {response.StatusCode}");
            }
        }
    }
}


