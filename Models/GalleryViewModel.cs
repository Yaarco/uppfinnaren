namespace Uppfinnaren.Models;

// Det som behövs för att visa en galleri-sida, både för alla alster och för en kategori
public class GalleryViewModel
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    public IEnumerable<Creation> Creations { get; set; } = new List<Creation>();
}
