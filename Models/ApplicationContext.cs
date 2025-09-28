using Microsoft.EntityFrameworkCore;
using Perpustakaan.Models.DB;

namespace Perpustakaan.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Buku> Bukus { get; set; }
        public DbSet<Peminjaman> Peminjamans { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relasi User → Peminjaman
            modelBuilder.Entity<Peminjaman>()
                .HasOne(p => p.User)
                .WithMany(u => u.Peminjaman)
                .HasForeignKey(p => p.UserId);

            // Relasi Buku → Peminjaman 
            modelBuilder.Entity<Peminjaman>()
                .HasOne(p => p.Buku)
                .WithMany(b => b.Peminjaman)
                .HasForeignKey(p => p.BukuId);

            // Tambahkan admin default
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    UserId = 1,
                    Username = "admin",
                    Email = "admin@gmail.com",
                    Password = "adminArjun123",
                    Role = "admin"
                }
            );
        }

    }
}
