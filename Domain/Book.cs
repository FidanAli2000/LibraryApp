namespace LibraryApp.Domain;

public class Book : BaseEntity
{
    public string? Title { get; set; }  
    public string? Description { get; set; } 

    public int AuthorId { get; set; }
    public int CategoryId { get; set; }


    public Author? Author { get; set; }
    public Category? Category { get; set; }
    public ICollection<Borrow>? Borrows { get; set; }
}
