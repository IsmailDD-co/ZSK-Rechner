using Microsoft.EntityFrameworkCore;
using ZSK.Models;

namespace ZSK.Data
{
    public class ZSKContext : DbContext
    {
        public ZSKContext(DbContextOptions<ZSKContext> options)
            : base(options)
        {
        }

        public DbSet<Tier> Tiere { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tier>().HasData(
                new Tier { TierId = 1, Name = "Kuh", WertInEuro = 2800 },
                new Tier { TierId = 2, Name = "Schaf", WertInEuro = 650 },
                new Tier { TierId = 3, Name = "Ziege", WertInEuro = 500 },
                new Tier { TierId = 4, Name = "Kleine Ziege", WertInEuro = 50 }
            );
        }
    }
}
