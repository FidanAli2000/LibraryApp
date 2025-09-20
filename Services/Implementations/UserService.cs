using LibraryApp.Configurations;
using LibraryApp.Domain;
using LibraryApp.Services.Interfaces;
using LibraryApp.Utilities;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services.Implementations;

public class UserService : BaseService, IUserService
{
    private readonly IEmailService _emailService;

    public UserService(AppDbContext context, IEmailService emailService) : base(context)
    {
        _emailService = emailService;
    }

    public User? RegisterUser(string firstName, string lastName, string username, string password, string email)
    {
        if (string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName) ||
            string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) ||
            string.IsNullOrEmpty(email))
            throw new ArgumentException("All fields are required");

        if (_context.Users.Any(u => u.Username == username))
            throw new Exception("Username already exists");

        if (_context.Users.Any(u => u.Email == email))
            throw new Exception("Email already exists");

        var user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Username = username,
            PasswordHash = PasswordHasher.HashPassword(password),
            Email = email,
            IsEmailVerified = false,
            OTP = OTPGenerator.GenerateOTP(),
            OTPExpiry = DateTime.Now.AddMinutes(30)
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        _emailService.SendOTP(email, user.OTP!);

        return null;
    }

    public User Login(string username, string password)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            throw new ArgumentException("Username and password are required");

        var user = _context.Users.FirstOrDefault(u => u.Username == username);
        if (user == null)
            throw new Exception("Invalid username or password");

        if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
            throw new Exception("Invalid username or password");

        if (!user.IsEmailVerified)
            throw new Exception("Email not verified. Please verify your email first.");

        return user;
    }

    public User? GetUserById(int id)
    {
        return _context.Users.Find(id);
    }

    public List<User> GetAllUsers()
    {
        return _context.Users.ToList();
    }

    public User? UpdateUser(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));

        var existingUser = _context.Users.Find(user.Id);
        if (existingUser == null)
            return null;

        _context.Entry(existingUser).CurrentValues.SetValues(user);
        _context.SaveChanges();
        return existingUser;
    }

    public bool DeleteUser(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null)
            return false;

        _context.Users.Remove(user);
        _context.SaveChanges();
        return true;
    }

    public bool VerifyEmail(string email, string otp)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(otp))
            return false;

        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
            return false;

        if (user.OTP == otp && user.OTPExpiry > DateTime.Now)
        {
            user.IsEmailVerified = true;
            user.OTP = null;
            user.OTPExpiry = null;
            _context.SaveChanges();
            return true;
        }

        return false;
    }

    public bool ForgotPassword(string email)
    {
        if (string.IsNullOrEmpty(email))
            return false;

        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
            return false;

        user.OTP = OTPGenerator.GenerateOTP();
        user.OTPExpiry = DateTime.Now.AddMinutes(30);
        _context.SaveChanges();

        _emailService.SendPasswordReset(email, user.OTP);
        return true;
    }

    public bool ResetPassword(string email, string otp, string newPassword)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(otp) || string.IsNullOrEmpty(newPassword))
            return false;

        var user = _context.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
            return false;

        if (user.OTP == otp && user.OTPExpiry > DateTime.Now)
        {
            user.PasswordHash = PasswordHasher.HashPassword(newPassword);
            user.OTP = null;
            user.OTPExpiry = null;
            _context.SaveChanges();
            return true;
        }

        return false;
    }
}