
using ContactsManagement.Business.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactsManagement.Data.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.HasIndex(c => c.PhoneNumber)
                      .IsUnique();
            });
        }
    }
}
