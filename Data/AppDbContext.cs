using Microsoft.EntityFrameworkCore;
using Uppfinnaren.Models;

namespace Uppfinnaren.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Creation> Creations { get; set; }
    public DbSet<Category> Categories { get; set; }
}
