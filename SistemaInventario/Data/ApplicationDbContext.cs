using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace SistemaInventario.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        
        public DbSet<SistemaInventario.Models.Producto> Productos { get; set; }
        public DbSet<SistemaInventario.Models.Categoria> Categorias { get; set; }
    }
}