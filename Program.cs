/*// See https://aka.ms/new-console-template for more information
using (var db = new AppDbContext()) {
    // Crear
    db.Add(new Producto { Nombre = "Laptop Linux Mint Edition", Precio = 999.99m });
    db.SaveChanges();
    
    // Leer
    var producto = db.Productos.First();
    Console.WriteLine($"Producto guardado en Docker: {producto.Nombre} - ${producto.Precio}");
}

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Registrar el contexto de la base de datos para Inyección de Dependencias
builder.Services.AddDbContext<AppDbContext>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// --- RUTAS (Endpoints) ---

// 1. Obtener todos los productos
app.MapGet("/productos", async (AppDbContext db) => 
    await db.Productos.ToListAsync());

// 2. Obtener un producto por ID
app.MapGet("/productos/{id}", async (int id, AppDbContext db) =>
    await db.Productos.FindAsync(id) is Producto p ? Results.Ok(p) : Results.NotFound());

// 3. Crear un nuevo producto
app.MapPost("/productos", async (Producto p, AppDbContext db) => {
    db.Productos.Add(p);
    await db.SaveChangesAsync();
    return Results.Created($"/productos/{p.Id}", p);
});

app.Run();
*/

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>();
var app = builder.Build();

// --- Lógica de Reintento para la Base de Datos ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var connected = false;
    var retries = 10;

    while (!connected && retries > 0)
    {
        try
        {
            // Intenta aplicar las migraciones automáticamente
            db.Database.Migrate();
            connected = true;
            Console.WriteLine("✅ Conectado a SQL Server con éxito.");
        }
        catch (Exception)
        {
            retries--;
            Console.WriteLine($"⚠️ Esperando a SQL Server... (Reintentos restantes: {retries})");
            Thread.Sleep(5000); // Espera 5 segundos antes de reintentar
        }
    }
}

// Tus rutas (endpoints) siguen aquí...
app.MapGet("/Productos", () => "API Lista");
app.Run();
