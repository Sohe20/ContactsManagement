
using ContactsManagement.Business.Interfaces;
using ContactsManagement.Business.Models;
using ContactsManagement.Data.Context;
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

        // Get All Contacts
        public async Task<IEnumerable<Contact>> GetAllAsync()
        {
            return await _context.Contacts
                .AsNoTracking()
                .ToListAsync();
        }

        // Get Contact By ID
        public async Task<Contact?> GetByIdAsync(int id)
        {
            return await _context.Contacts.FindAsync(id);
        }

        // Get Contact By Phone Number
        public async Task<Contact?> GetByPhoneNumberAsync(string phoneNumber)
        {
            return await _context.Contacts
                .FirstOrDefaultAsync(c => c.PhoneNumber == phoneNumber);
        }

        // Create Contact
        public async Task CreateAsync(Contact contact)
        {
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
        }

        // Update Contact
        public async Task UpdateAsync(Contact contact)
        {
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
        }

        // Delete Contact
        public async Task DeleteAsync(int id)
        {
            var contact = await GetByIdAsync(id);

            if (contact is not null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
            }
        }

        // Search Contact
        public async Task<IEnumerable<Contact>> SearchAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllAsync();
            }

            searchTerm = searchTerm.Trim();

            return await _context.Contacts
                .AsNoTracking()
                .Where(c =>
                    c.FirstName.Contains(searchTerm) ||
                    (c.LastName != null && c.LastName.Contains(searchTerm)) ||
                    c.PhoneNumber.Contains(searchTerm))
                .ToListAsync();
        }
    }
}
