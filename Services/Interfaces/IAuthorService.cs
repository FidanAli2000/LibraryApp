using LibraryApp.Domain;

namespace LibraryApp.Services.Interfaces;

public interface IAuthorService
{
    public Author AddAuthor(Author author);
    public Author GetAuthorById(int id);
    public List<Author> GetAllAuthors();
    public Author UpdateAuthor(Author author);
    public bool DeleteAuthor(int id);
}
