using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data
{
    public class ProductDbContext : DbContext
    {
        public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Nome = "Hambúrguer", Preco = 25.00m, Categoria = "Lanches" },
                new Product { Id = 2, Nome = "Pizza", Preco = 40.00m, Categoria = "Massas" },
                new Product { Id = 3, Nome = "Refrigerante", Preco = 8.00m, Categoria = "Bebidas" },
                new Product { Id = 4, Nome = "Batata Frita", Preco = 15.00m, Categoria = "Porções" }
            );
        }
    }
}