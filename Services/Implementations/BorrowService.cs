using LibraryApp.Configurations;
using LibraryApp.Domain;
using LibraryApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services.Implementations;

public class BorrowService : BaseService, IBorrowService
{
    public BorrowService(AppDbContext context) : base(context)
    {
    }

    public Borrow BorrowBook(int bookId, int userId)
    {
        var book = _context.Books.Find(bookId);
        if (book == null) throw new Exception("Don't Found Book");

        var user = _context.Users.Find(userId);
        if (user == null) throw new Exception("Don't Found User");

        var activeBorrow = _context.Borrows
            .FirstOrDefault(b => b.BookId == bookId && b.ReturnDate == null);
        if (activeBorrow != null) throw new Exception("Borrow To Book");

        var borrow = new Borrow
        {
            BookId = bookId,
            UserId = userId,
            BorrowDate = DateTime.Now,
            DueDate = DateTime.Now.AddDays(14),
            ReturnDate = null
        };

        _context.Borrows.Add(borrow);
        _context.SaveChanges();
        return borrow;
    }

    public List<Borrow> GetAllBorrows()
    {
        return _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.User)
            .ToList();
    }

    public Borrow GetBorrowById(int id)
    {
        return _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.User)
            .FirstOrDefault(b => b.Id == id);
    }

    public List<Borrow> GetBorrowsByUserId(int userId)
    {
        return _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.User)
            .Where(b => b.UserId == userId)
            .ToList();
    }

    public List<Borrow> GetActiveBorrows()
    {
        return _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.User)
            .Where(b => b.ReturnDate == null)
            .ToList();
    }

    public List<Borrow> GetOverdueBorrows()
    {
        return _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.User)
            .Where(b => b.ReturnDate == null && b.DueDate < DateTime.Now)
            .ToList();
    }

    public Borrow ReturnBook(int borrowId)
    {
        var borrow = _context.Borrows
            .Include(b => b.Book)
            .Include(b => b.User)
            .FirstOrDefault(b => b.Id == borrowId);

        if (borrow == null)
            throw new Exception("Don't Found Borrow");

        if (borrow.ReturnDate != null)
            throw new Exception("Return Book");

        borrow.ReturnDate = DateTime.Now;
        _context.SaveChanges();

        return borrow;
    }
}