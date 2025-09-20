namespace LibraryApp.Domain;

public class Borrow : BaseEntity
{
    public int UserId { get; set; }
    public int BookId { get; set; }

    public User? User { get; set; }
    public Book? Book { get; set; }

    public DateTime BorrowDate { get; set; } = DateTime.Now; 
    public DateTime? ReturnDate { get; set; }
    public DateTime DueDate { get; internal set; }
}
