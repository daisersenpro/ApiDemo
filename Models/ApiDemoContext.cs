using Microsoft.EntityFrameworkCore;

namespace ApiDemo.Models
{
    // DbContext: Clase que representa la conexión con la Base de Datos
    // Hereda de DbContext (viene de Entity Framework Core)
    public class ApiDemoContext : DbContext
    {
        // Constructor: Se ejecuta cuando se crea una instancia del context
        // DbContextOptions<ApiDemoContext> options: Son las opciones de configuración (conexión, etc)
        public ApiDemoContext(DbContextOptions<ApiDemoContext> options) : base(options)
        {
        }

        // DbSet: Representa una tabla en la BD
        // DbSet<Envio> Envios : Aquí "Envios" es la propiedad que usamos en el código
        // Cuando ejecutes Entity Framework, crea una tabla llamada "Envios" en SQL Server
        public DbSet<Envio> Envios { get; set; }
    }
}
