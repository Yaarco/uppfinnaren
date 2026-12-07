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

    // Enkel symbol som visas istället för bild tills vidare
    public string Icon { get; set; } = "";
}
