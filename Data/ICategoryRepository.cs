using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

// Gränssnitt för att hämta kategorier
public interface ICategoryRepository
{
    List<Category> GetAll();
    Category? GetById(int id);
}
