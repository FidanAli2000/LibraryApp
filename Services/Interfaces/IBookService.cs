using LibraryApp.Domain;

namespace LibraryApp.Services.Interfaces;

public interface IBookService
{
    Book AddBook(Book book);
    Book? GetBookById(int id);
    List<Book> GetAllBooks();
    Book? UpdateBook(Book book);
    bool DeleteBook(int id);
}