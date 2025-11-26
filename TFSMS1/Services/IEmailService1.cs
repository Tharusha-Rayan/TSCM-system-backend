//using SendGrid.Helpers.Mail;
//using SendGrid;

namespace paymentManager.Services
{
    public interface IEmailService
    {

        Task SendWelcomeEmailAsync(string recipientEmail, string setPasswordLink);

        // For users who click "Forgot Password"
        Task SendPasswordResetLinkAsync(string recipientEmail, string setPasswordLink);

        // For when an admin resets a user's password
        Task SendAdminInitiatedPasswordResetAsync(string recipientEmail, string setPasswordLink);

    }
}