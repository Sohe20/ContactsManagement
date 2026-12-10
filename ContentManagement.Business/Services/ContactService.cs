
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

        // Normalize Persian and Arabic digits
        private static string NormalizePhoneNumber(string phone)
        {
            return phone.Trim()
                .Replace('۰', '0')
                .Replace('۱', '1')
                .Replace('۲', '2')
                .Replace('۳', '3')
                .Replace('۴', '4')
                .Replace('۵', '5')
                .Replace('۶', '6')
                .Replace('۷', '7')
                .Replace('۸', '8')
                .Replace('۹', '9')
                .Replace('٠', '0')
                .Replace('١', '1')
                .Replace('٢', '2')
                .Replace('٣', '3')
                .Replace('٤', '4')
                .Replace('٥', '5')
                .Replace('٦', '6')
                .Replace('٧', '7')
                .Replace('٨', '8')
                .Replace('٩', '9');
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
            contact.PhoneNumber =
                NormalizePhoneNumber(contact.PhoneNumber);

            var existingContact = await _repository
                .GetByPhoneNumberAsync(contact.PhoneNumber);

            if (existingContact != null)
            {
                throw new InvalidOperationException(
                    "این شماره تلفن قبلاً ثبت شده است.");
            }

            await _repository.CreateAsync(contact);
        }

        // Update Contact
        public async Task UpdateAsync(Contact contact)
        {
            contact.PhoneNumber =
                NormalizePhoneNumber(contact.PhoneNumber);

            var existingContact = await _repository
                .GetByPhoneNumberAsync(contact.PhoneNumber);

            if (existingContact != null &&
                existingContact.Id != contact.Id)
            {
                throw new InvalidOperationException(
                    "این شماره تلفن قبلاً برای مخاطب دیگری ثبت شده است.");
            }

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
