
using ContactsManagement.Business.Interfaces;
using ContactsManagement.Data.Context;
using ContactsManagement.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactsManagement.Business.Services
{
    public class ContactService : IContactService
    {
       private readonly AppDbContext _context;

       public ContactService(AppDbContext context)
        {
            _context = context;
        }

        // Get All Contacts
        public async Task<IEnumerable<Contact>> GetAllAsync()
        {
            return await _context.Contacts.ToListAsync();
        }

        // Get contact by ID
        public async Task<Contact?> GetByIdAsync(int id)
        {
            return await _context.Contacts.FindAsync(id);
        }


        // Create contact
        public async Task CreateAsync(Contact contact) 
        {
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
        }


        // Update contact 
        public async Task UpdateAsync(Contact contact) 
        {
             _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
        }

        // Delete contact
        public async Task DeleteAsync(int id) 
        {
            var contact = await _context.Contacts.FindAsync(id);

            if (contact != null) { 
               _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
            }
        }


        // Search contact
        public async Task<IEnumerable<Contact>> SearchAsync(string searchTerm) 
        {
            return await _context.Contacts
                 .Where(c =>
                   c.FirstName.Contains(searchTerm) ||
                   c.LastName.Contains(searchTerm) ||
                   c.PhoneNumber.Contains(searchTerm))
                 .ToListAsync();
        
        }


    }
}
