using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

// Fyller databasen med kategorier och alster när programmet startar
public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        // Lägg bara in data om databasen är tom
        if (context.Categories.Any())
        {
            return;
        }

        var furniture = new Category
        {
            Id = 1,
            Name = "Möbler",
            Description = "Bord, bänkar och annat man kan sitta vid eller ställa saker på."
        };
        var toys = new Category
        {
            Id = 2,
            Name = "Leksaker",
            Description = "Små saker att leka med, eller bara titta på."
        };
        var sculptures = new Category
        {
            Id = 3,
            Name = "Skulpturer",
            Description = "Konst av trä som inte behöver göra någon nytta."
        };
        var inventions = new Category
        {
            Id = 4,
            Name = "Uppfinningar",
            Description = "Tokiga påhitt som löser problem ingen visste att de hade."
        };

        context.Categories.AddRange(furniture, toys, sculptures, inventions);

        context.Creations.AddRange(
            // Möbler
            new Creation
            {
                Id = 1,
                Name = "Ståbord med böjda ben",
                Description = "Runt ståbord med mörkbetsad skiva. Benen är formlimmade i tunna lameller så att de svänger ut som ett par danssteg.",
                Material = "Björk och ek",
                Year = 2023,
                Price = 3900,
                Images = new() { "/images/stabord-1.png", "/images/stabord-2.png" },
                Category = furniture
            },
            new Creation
            {
                Id = 2,
                Name = "Matbord i furu",
                Description = "Stort bockbord i massiv furu med kryssben och kilade genomgående tappar. Går att ta isär utan verktyg.",
                Material = "Furu",
                Year = 2024,
                Price = 8500,
                Images = new() { "/images/furubord-1.png", "/images/furubord-2.png" },
                Category = furniture
            },
            new Creation
            {
                Id = 3,
                Name = "Skobänk",
                Description = "Enkel och stadig bänk för hallen med ribbhylla för skorna. Bänken på bild två har redan hittat ett hem.",
                Material = "Furu",
                Year = 2024,
                Price = 1600,
                Images = new() { "/images/skobank-1.png", "/images/skobank-2.png" },
                Category = furniture
            },
            new Creation
            {
                Id = 4,
                Name = "Pusselpall",
                Description = "En pall som går att plocka isär till ett pussel med 24 bitar, och tillbaka igen.",
                Material = "Bok",
                Year = 2025,
                Price = 1750,
                Category = furniture
            },

            // Leksaker
            new Creation
            {
                Id = 5,
                Name = "Snidat hus med skorsten",
                Description = "Ett litet handsnidat hus med extra hög skorsten. Perfekt på fönsterbrädan eller som pjäs i ett eget spel.",
                Material = "Lind",
                Year = 2022,
                Price = 350,
                Images = new() { "/images/snidat-hus.png" },
                Category = toys
            },
            new Creation
            {
                Id = 6,
                Name = "Träkanon",
                Description = "En liten kanon på hjul med svärtad pipa. Skjuter inget, men ser farlig ut på bokhyllan.",
                Material = "Björk och lind",
                Year = 2022,
                Price = 450,
                Images = new() { "/images/kanon-1.png", "/images/kanon-2.png" },
                Category = toys
            },
            new Creation
            {
                Id = 7,
                Name = "Kulbana",
                Description = "En kulbana i sex våningar där kulan tar en ny väg varje gång.",
                Material = "Björk",
                Year = 2023,
                Price = 1100,
                Category = toys
            },
            new Creation
            {
                Id = 8,
                Name = "Snurrtopp",
                Description = "Svarvad snurrtopp som snurrar i över en minut med rätt teknik.",
                Material = "Valnöt",
                Year = 2021,
                Price = 150,
                Category = toys
            },

            // Skulpturer
            new Creation
            {
                Id = 9,
                Name = "Klosskulptur",
                Description = "Ett balansexperiment av spillbitar från verkstaden. Inget lim, bara tålamod.",
                Material = "Spillvirke",
                Year = 2025,
                Price = 900,
                Images = new() { "/images/klosskulptur.png" },
                Category = sculptures
            },
            new Creation
            {
                Id = 10,
                Name = "Fisk av drivved",
                Description = "En stor fisk byggd av drivved som hittats längs stranden.",
                Material = "Drivved",
                Year = 2020,
                Price = 1400,
                Category = sculptures
            },
            new Creation
            {
                Id = 11,
                Name = "Spiraltornet",
                Description = "Ett torn av tunna ribbor som vrider sig ett helt varv från botten till toppen.",
                Material = "Ask",
                Year = 2024,
                Price = 2200,
                Category = sculptures
            },
            new Creation
            {
                Id = 12,
                Name = "Rotansiktet",
                Description = "Ett ansikte snidat ur en gammal trädrot. Ser lite olika ut beroende på humöret.",
                Material = "Björkrot",
                Year = 2023,
                Price = 1300,
                Category = sculptures
            },

            // Uppfinningar
            new Creation
            {
                Id = 13,
                Name = "Självgungande gungstol",
                Description = "En gungstol med inbyggd pendel som håller igång gungandet i upp till tio minuter.",
                Material = "Björk och mässing",
                Year = 2019,
                Price = 4500,
                Category = inventions
            },
            new Creation
            {
                Id = 14,
                Name = "Smörknivshållare med vev",
                Description = "Veva fram smörkniven ur sitt lilla trähus. Helt onödig, helt underbar.",
                Material = "Ek",
                Year = 2021,
                Price = 650,
                Category = inventions
            },
            new Creation
            {
                Id = 15,
                Name = "Fågelholk med ringklocka",
                Description = "Holken plingar när en fågel landar på pinnen, så du aldrig missar ett besök.",
                Material = "Furu och koppar",
                Year = 2020,
                Price = 890,
                Category = inventions
            },
            new Creation
            {
                Id = 16,
                Name = "Vantvärmare på hjul",
                Description = "En liten vagn som rullar fram till elementet och håller vantarna varma.",
                Material = "Asp och läder",
                Year = 2023,
                Price = 1200,
                Category = inventions
            }
        );

        context.SaveChanges();
    }
}
