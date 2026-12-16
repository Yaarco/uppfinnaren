using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

// Gränssnitt för att hämta alster. Gör det lätt att byta datakälla senare.
public interface ICreationRepository
{
    List<Creation> GetAll();
    Creation? GetById(int id);
    List<Creation> GetByCategory(int categoryId);
}
