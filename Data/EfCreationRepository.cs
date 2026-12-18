using Microsoft.EntityFrameworkCore;
using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

// Hämtar alster från databasen via Entity Framework
public class EfCreationRepository : ICreationRepository
{
    private readonly AppDbContext _context;

    public EfCreationRepository(AppDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Creation> GetAll()
    {
        return _context.Creations
            .Include(c => c.Category)
            .OrderBy(c => c.Name)
            .ToList();
    }

    public Creation? GetById(int id)
    {
        return _context.Creations
            .Include(c => c.Category)
            .FirstOrDefault(c => c.Id == id);
    }

    // Filtrerar fram alla alster i en viss kategori
    public IEnumerable<Creation> GetByCategory(int categoryId)
    {
        return _context.Creations
            .Include(c => c.Category)
            .Where(c => c.CategoryId == categoryId)
            .OrderBy(c => c.Name)
            .ToList();
    }
}
