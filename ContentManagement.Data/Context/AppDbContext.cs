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
    }
}