namespace LibraryApp.Domain;

public class User : BaseEntity
{
    public string? FirstName { get; set; } 
    public string? LastName { get; set; }
    public string? Username { get; set; }
    public string? Email { get; set; } 
    public string? PasswordHash { get; set; } 
    public bool IsEmailVerified { get; set; } = false;
    public string? OTP { get; set; }
    public DateTime? OTPExpiry { get; set; }

    public virtual ICollection<Borrow>? Borrows { get; set; }
}