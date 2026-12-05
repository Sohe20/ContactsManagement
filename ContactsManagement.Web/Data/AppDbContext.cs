using Microsoft.EntityFrameworkCore;
using ContactsManagement.Web.Models;

namespace ContactsManagement.Web.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Contact> Contacts { get; set; }
    }
}