using EFCore.Session01.Models;
using Microsoft.EntityFrameworkCore;
namespace EFCore.Session01.Contexts
{
    internal class ShoppingSystemDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = .; Database = ShoppingSystem; Trusted_Connection=True; Encrypt=False");
        }
        public DbSet<Product> Products { get; set; }
    }
}
