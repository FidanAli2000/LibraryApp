using LibraryApp.Configurations;
using LibraryApp.Domain;
using LibraryApp.Services.Interfaces;

namespace LibraryApp.Services.Implementations;

public class CategoryService : BaseService, ICategoryService
{
    public CategoryService(AppDbContext context) : base(context)
    {
    }

    public Category AddCategory(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
        return category;
    }

    public bool DeleteCategory(int id)
    {
        var category = _context.Categories.Find(id);
        if (category == null) return false;

        _context.Categories.Remove(category);
        _context.SaveChanges();
        return true;
    }

    public List<Category> GetAllCategories()
    {
        return _context.Categories.ToList();
    }

    public Category GetCategoryById(int id)
    {
        return _context.Categories.Find(id);
    }

    public Category UpdateCategory(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
        return category;
    }
}