using System.Net;
using System.Net.Mail;
using LibraryApp.Services.Interfaces;
using LibraryApp.Settings;

namespace LibraryApp.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;

    public EmailService(EmailSettings emailSettings)
    {
        _emailSettings = emailSettings;
    }

    public void SendOTP(string email, string otpCode)
    {
        try
        {
            var smtpClient = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.Port)
            {
                Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.Password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = "Library App - Your OTP Code",
                Body = $"Your OTP code: {otpCode}\nThis code is valid for 30 minutes.",
                IsBodyHtml = false
            };
            mailMessage.To.Add(email);

            smtpClient.Send(mailMessage);
            Console.WriteLine($"✅ OTP email sent to: {email}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Email sending failed: {ex.Message}");
            Console.WriteLine($"📧 Your OTP Code: {otpCode}");
        }
    }

    public void SendPasswordReset(string email, string resetToken)
    {
        try
        {
            var smtpClient = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.Port)
            {
                Credentials = new NetworkCredential(_emailSettings.SenderEmail, _emailSettings.Password),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = "Library App - Password Reset",
                Body = $"Your password reset code: {resetToken}",
                IsBodyHtml = false
            };
            mailMessage.To.Add(email);

            smtpClient.Send(mailMessage);
            Console.WriteLine($"✅ Password reset email sent to: {email}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Email sending failed: {ex.Message}");
            Console.WriteLine($"📧 Your Password Reset Code: {resetToken}");
        }
    }
}