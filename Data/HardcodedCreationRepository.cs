using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

// Alstren är hårdkodade i en lista här tills vidare
public class HardcodedCreationRepository : ICreationRepository
{
    private readonly List<Creation> _creations = new()
    {
        new Creation
        {
            Id = 1,
            Name = "Ståbord med böjda ben",
            Description = "Runt ståbord med mörkbetsad skiva. Benen är formlimmade i tunna lameller så att de svänger ut som ett par danssteg.",
            Material = "Björk och ek",
            Year = 2023,
            Price = 3900,
            Images = new() { "/images/stabord-1.png", "/images/stabord-2.png" }
        },
        new Creation
        {
            Id = 2,
            Name = "Snidat hus med skorsten",
            Description = "Ett litet handsnidat hus med extra hög skorsten. Perfekt på fönsterbrädan eller som pjäs i ett eget spel.",
            Material = "Lind",
            Year = 2022,
            Price = 350,
            Images = new() { "/images/snidat-hus.png" }
        },
        new Creation
        {
            Id = 3,
            Name = "Träkanon",
            Description = "En liten kanon på hjul med svärtad pipa. Skjuter inget, men ser farlig ut på bokhyllan.",
            Material = "Björk och lind",
            Year = 2022,
            Price = 450,
            Images = new() { "/images/kanon-1.png", "/images/kanon-2.png" }
        },
        new Creation
        {
            Id = 4,
            Name = "Matbord i furu",
            Description = "Stort bockbord i massiv furu med kryssben och kilade genomgående tappar. Går att ta isär utan verktyg.",
            Material = "Furu",
            Year = 2024,
            Price = 8500,
            Images = new() { "/images/furubord-1.png", "/images/furubord-2.png" }
        },
        new Creation
        {
            Id = 5,
            Name = "Skobänk",
            Description = "Enkel och stadig bänk för hallen med ribbhylla för skorna. Bänken på bild två har redan hittat ett hem.",
            Material = "Furu",
            Year = 2024,
            Price = 1600,
            Images = new() { "/images/skobank-1.png", "/images/skobank-2.png" }
        },
        new Creation
        {
            Id = 6,
            Name = "Klosskulptur",
            Description = "Ett balansexperiment av spillbitar från verkstaden. Ingen lim, bara tålamod.",
            Material = "Spillvirke",
            Year = 2025,
            Price = 900,
            Images = new() { "/images/klosskulptur.png" }
        }
    };

    public List<Creation> GetAll()
    {
        return _creations;
    }

    public Creation? GetById(int id)
    {
        return _creations.FirstOrDefault(c => c.Id == id);
    }
}
