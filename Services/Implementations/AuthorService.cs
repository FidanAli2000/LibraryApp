namespace LibraryApp.Services.Implementations;
using LibraryApp.Configurations;
using LibraryApp.Domain;
using LibraryApp.Services.Interfaces;
using System.Collections.Generic;

public class AuthorService : BaseService, IAuthorService
{
    public AuthorService(AppDbContext context) : base(context)
    {
    }

    public Author AddAuthor(Author author)
    {
        _context.Authors.Add(author);
        _context.SaveChanges();  
        return author;        
    }

    public bool DeleteAuthor(int id)
    {
        var author = _context.Authors.Find(id);
        if (author == null) return false;

        _context.Authors.Remove(author);
        _context.SaveChanges();
        return true;
    }

    public List<Author> GetAllAuthors()
    {
        return _context.Authors.ToList();
    }

    public Author GetAuthorById(int id)
    {
        return _context.Authors.Find(id);
    }

    public Author UpdateAuthor(Author author)
    {
        _context.Authors.Update(author);
        _context.SaveChanges();
        return author;
    }
}  
