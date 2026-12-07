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
            Name = "Självgungande gungstol",
            Description = "En gungstol med inbyggd pendel som håller igång gungandet i upp till tio minuter.",
            Material = "Björk och mässing",
            Year = 2019,
            Price = 4500,
            Icon = "🪑"
        },
        new Creation
        {
            Id = 2,
            Name = "Smörknivshållare med vev",
            Description = "Veva fram smörkniven ur sitt lilla trähus. Helt onödig, helt underbar.",
            Material = "Ek",
            Year = 2021,
            Price = 650,
            Icon = "🧈"
        },
        new Creation
        {
            Id = 3,
            Name = "Fågelholk med ringklocka",
            Description = "Holken plingar när en fågel landar på pinnen, så du aldrig missar ett besök.",
            Material = "Furu och koppar",
            Year = 2020,
            Price = 890,
            Icon = "🐦"
        },
        new Creation
        {
            Id = 4,
            Name = "Kugghjulsklocka",
            Description = "Väggklocka där alla kugghjul är snidade för hand och syns genom fronten.",
            Material = "Valnöt",
            Year = 2022,
            Price = 3200,
            Icon = "⚙️"
        },
        new Creation
        {
            Id = 5,
            Name = "Vantvärmare på hjul",
            Description = "En liten vagn som rullar fram till elementet och håller vantarna varma.",
            Material = "Asp och läder",
            Year = 2023,
            Price = 1200,
            Icon = "🧤"
        },
        new Creation
        {
            Id = 6,
            Name = "Pusselpall",
            Description = "En pall som går att plocka isär till ett pussel med 24 bitar, och tillbaka igen.",
            Material = "Bok",
            Year = 2024,
            Price = 1750,
            Icon = "🧩"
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
