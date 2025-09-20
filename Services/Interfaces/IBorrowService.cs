using LibraryApp.Domain;

namespace LibraryApp.Services.Interfaces;

public interface IBorrowService
{
    public Borrow BorrowBook(int bookId, int userId);
    public Borrow ReturnBook(int borrowId);
    public Borrow GetBorrowById(int id);
    public List<Borrow> GetAllBorrows();
    public List<Borrow> GetBorrowsByUserId(int userId);
}
