namespace Uppfinnaren.Models;

// Det som behövs för att visa en galleri-sida, både för alla alster och för en kategori
public class GalleryViewModel
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public List<Category> Categories { get; set; } = new();
    public List<Creation> Creations { get; set; } = new();
}
