namespace Uppfinnaren.Models;

// En kategori som alster kan tillhöra, t.ex. möbler eller leksaker
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";

    public List<Creation> Creations { get; set; } = new();
}
