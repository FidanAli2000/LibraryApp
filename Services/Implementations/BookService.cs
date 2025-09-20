using LibraryApp.Configurations;
using LibraryApp.Domain;
using LibraryApp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services.Implementations;

public class BookService : BaseService, IBookService  
{
    public BookService(AppDbContext context) : base(context)
    {
    }

    public Book AddBook(Book book)
    {
        _context.Books.Add(book);
        _context.SaveChanges();
        return book;
    }

    public List<Book> GetAllBooks()
    {
        try
        {
            return _context.Books.ToList() ?? new List<Book>();  
        }
        catch (Exception)
        {
            return new List<Book>();  
        }
    }
    public Book? GetBookById(int id)
    {
        return _context.Books.Find(id);
    }

    public Book? UpdateBook(Book book)
    {
        var existingBook = _context.Books.Find(book.Id);
        if (existingBook == null) return null;

        _context.Entry(existingBook).CurrentValues.SetValues(book);
        _context.SaveChanges();
        return existingBook;
    }

    public bool DeleteBook(int id)
    {
        var book = _context.Books.Find(id);
        if (book == null) return false;

        _context.Books.Remove(book);
        _context.SaveChanges();
        return true;
    }
}