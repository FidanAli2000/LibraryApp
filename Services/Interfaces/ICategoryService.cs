using LibraryApp.Domain;

namespace LibraryApp.Services.Interfaces;

public interface ICategoryService
{
    public Category AddCategory(Category category);
    public Category GetCategoryById(int id);
    public List<Category> GetAllCategories();
    public Category UpdateCategory(Category category);
    public bool DeleteCategory(int id);
}
