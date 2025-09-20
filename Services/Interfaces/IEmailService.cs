namespace LibraryApp.Services.Interfaces;

public interface IEmailService
{
    void SendOTP(string email, string otpCode);
    void SendPasswordReset(string email, string resetToken);
}