using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

// Hämtar kategorier från databasen via Entity Framework
public class EfCategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public EfCategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Category> GetAll()
    {
        return _context.Categories
            .OrderBy(c => c.Name)
            .ToList();
    }

    public Category? GetById(int id)
    {
        return _context.Categories.FirstOrDefault(c => c.Id == id);
    }
}
