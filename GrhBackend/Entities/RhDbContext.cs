using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace GrhBackend.Entities
{
    public class RhDbContext(DbContextOptions<RhDbContext> options) : DbContext(options)
    {
        public DbSet<Departement> Departements { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

        }
    }
}
