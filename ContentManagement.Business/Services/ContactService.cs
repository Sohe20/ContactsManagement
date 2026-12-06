using ContactsManagement.Business.Interfaces;
using ContactsManagement.Business.Models;

namespace ContactsManagement.Business.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _repository;

        public ContactService(IContactRepository repository)
        {
            _repository = repository;
        }

        // Get All Contacts
        public async Task<IEnumerable<Contact>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        // Get Contact By ID
        public async Task<Contact?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        // Create Contact
        public async Task CreateAsync(Contact contact)
        {
            await _repository.CreateAsync(contact);
        }

        // Update Contact
        public async Task UpdateAsync(Contact contact)
        {
            await _repository.UpdateAsync(contact);
        }

        // Delete Contact
        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        // Search Contact
        public async Task<IEnumerable<Contact>> SearchAsync(string searchTerm)
        {
            return await _repository.SearchAsync(searchTerm);
        }
    }
}

