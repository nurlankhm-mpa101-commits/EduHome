using EduHome.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace EduHome.Context
{
    // Наследуемся от IdentityDbContext для поддержки пользователей
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Teacher> Teachers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // Важно вызвать для Identity

            // Конфигурация Teacher (HasOne-WithMany если нужно)
            modelBuilder.Entity<Teacher>(entity =>
            {
                entity.Property(t => t.FullName).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Rank).IsRequired().HasMaxLength(100);
            });
        }
    }
}