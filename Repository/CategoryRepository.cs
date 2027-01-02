using ApiEcommerce.Data;
using ApiEcommerce.Models;
using ApiEcommerce.Repository.IRepository;

namespace ApiEcommerce.Repository;

public class CategoryRepository(ApplicationDbContext db) : ICategoryRepository
{
    // Fields
    private readonly ApplicationDbContext _db = db;

    public ICollection<Category> GetCategories()
        => [.. _db.Categories.OrderBy(c => c.Name)];

    public Category GetCategory(int id)
        => _db.Categories.FirstOrDefault(c => c.Id == id) 
           ?? throw new InvalidOperationException($"Category with id '{id}' does not exists");

    public bool CategoryExists(int id)
        => _db.Categories.Any(c => c.Id == id);

    public bool CategoryExists(string name)
        => _db.Categories.Any(c => string.Equals(
            c.Name, 
            name, 
            StringComparison.OrdinalIgnoreCase)
        );

    public bool CreateCategory(Category category)
    {
        category.CreationDate = DateTime.Now;
        _db.Categories.Add(category);
        return Save();
    }

    public bool UpdateCategory(Category category)
    {
        category.CreationDate = DateTime.Now;
        _db.Categories.Update(category);
        return Save();
    }

    public bool DeleteCategory(Category category)
    {
        _db.Categories.Remove(category);
        return Save();
    }

    public bool Save()
        => _db.SaveChanges() > 0;
}