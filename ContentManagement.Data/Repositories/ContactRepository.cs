
using ContactsManagement.Business.Interfaces;
using ContactsManagement.Business.Models;
using ContactsManagement.Data.Context;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;

namespace ContactsManagement.Data.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;

        public ContactRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contact>> GetAllAsync()
        {
            return await _context.Contacts.ToListAsync();
        }

        public async Task<Contact?> GetByIdAsync(int id)
        {
            return await _context.Contacts.FindAsync(id);
        }

        public async Task CreateAsync(Contact contact)
        {
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Contact contact)
        {
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var contact = await GetByIdAsync(id);

            if (contact is not null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Contact>> SearchAsync(string searchTerm)
        {
            return await _context.Contacts
                .Where(c => c.FirstName.Contains(searchTerm) ||
                            c.LastName.Contains(searchTerm) ||
                            c.PhoneNumber.Contains(searchTerm))
                .ToListAsync();
        }
    }
}
