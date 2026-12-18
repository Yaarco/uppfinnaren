using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

// Gränssnitt för att hämta alster. Gör det lätt att byta datakälla senare.
public interface ICreationRepository
{
    IEnumerable<Creation> GetAll();
    Creation? GetById(int id);
    IEnumerable<Creation> GetByCategory(int categoryId);
}
