using dropdownlistdemo.Models;
using Microsoft.EntityFrameworkCore;

namespace dropdownlistdemo.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options) { }


        //Propiedades DbSet

        public DbSet<Sucursal>  Sucursales { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Sucursal>().HasData(
                new Sucursal {Id=1,Nombre="Sucursal Principal",Direccion="123 calle principal" },
               new Sucursal { Id = 2, Nombre = "Sucursal Central", Direccion = "456 calle central" }

                );

            modelBuilder.Entity<Categoria>().HasData(new Categoria { Id = 1, Nombre = "Aperitivos", SucursalId = 1 },
                new Categoria { Id = 2, Nombre = "Plato Principal", SucursalId = 2 });

            modelBuilder.Entity<Producto>().HasData( new Producto { Id = 1,Nombre="Rollitos de Primavera",Precio=4.99,CategoriaId=1 },
                new Producto { Id = 2,Nombre="Hamburguesa vegana",Precio=45.2, CategoriaId=2 });
        }

    }
}
