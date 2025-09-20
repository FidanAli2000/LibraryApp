using LibraryApp.Domain;

namespace LibraryApp.Services.Interfaces;

public interface IUserService
{
    User? RegisterUser(string firstName, string lastName, string username, string password, string email);
    User Login(string username, string password);
    bool VerifyEmail(string email, string otp);
    bool ForgotPassword(string email);
    bool ResetPassword(string email, string otp, string newPassword);
    User? GetUserById(int id);
    List<User> GetAllUsers();
    User? UpdateUser(User user);
    bool DeleteUser(int id);
}