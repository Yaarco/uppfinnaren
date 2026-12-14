namespace Uppfinnaren.Models;

// Ett alster (en skapelse) som visas i galleriet
public class Creation
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string Material { get; set; } = "";
    public int Year { get; set; }
    public decimal Price { get; set; }

    // Sökvägar till bilder i wwwroot/images. Första bilden visas i galleriet.
    public List<string> Images { get; set; } = new();

    // Vilken kategori alstret tillhör
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
