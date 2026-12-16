using Microsoft.EntityFrameworkCore;
using Uppfinnaren.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Tillfällig databas i minnet, töms när programmet stängs
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("Uppfinnaren"));

// Alster och kategorier hämtas från databasen
builder.Services.AddScoped<ICreationRepository, EfCreationRepository>();
builder.Services.AddScoped<ICategoryRepository, EfCategoryRepository>();

var app = builder.Build();

// Fyll databasen med startdata
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    SeedData.Initialize(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
