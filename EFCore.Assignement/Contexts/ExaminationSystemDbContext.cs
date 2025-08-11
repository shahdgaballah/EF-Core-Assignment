using EFCore.Session01.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore.Session01.Contexts
{
    internal class ExaminationSystemDbContext: DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; Database= ExaminationSystem; Trusted_Connection=True; Encrypt=False");
        }

        public DbSet<Student> Students { get; set; }
    }
}
