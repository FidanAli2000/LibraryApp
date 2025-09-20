namespace LibraryApp.Domain;

public class Category: BaseEntity
{
    public string? CategoryName { get; set; }
    public ICollection<Book>? Books { get; set; }

}
