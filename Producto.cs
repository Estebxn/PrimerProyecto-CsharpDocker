using Microsoft.EntityFrameworkCore;

// 1. La clase que representa tu tabla
public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

// 2. El Contexto de la base de datos (El puente entre C# y SQL)
public class AppDbContext : DbContext
{
    public DbSet<Producto> Productos => Set<Producto>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Intenta leer de la variable de entorno de Docker, si no existe, usa la local
        var connString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                         ?? "Server=localhost,1433;Database=TiendaDb;User Id=sa;Password=Docker810740.;TrustServerCertificate=True";

        optionsBuilder.UseSqlServer(connString);
    }
}