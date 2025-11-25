using Microsoft.EntityFrameworkCore;
using ProductService.Data;

var builder = WebApplication.CreateBuilder(args);

// --- CORRECTION 1 : Activer le moteur de Vues (MVC) ---
builder.Services.AddControllersWithViews();
// (Avant vous aviez AddControllers qui ne gère pas le HTML)

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuration DB
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

// Migration DB au démarrage
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ProductDbContext>();
        context.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Erreur DB: " + ex.Message);
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles(); // Important pour le CSS/JS
app.UseRouting();
app.UseAuthorization();

// --- CORRECTION 2 : Ajouter la route par défaut vers Home/Index ---
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
// (C'est cette ligne qui redirige "/" vers "HomeController")

app.MapControllers(); // Garde les routes API pour Swagger

app.Run();