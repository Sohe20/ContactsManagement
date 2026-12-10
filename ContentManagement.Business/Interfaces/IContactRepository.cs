
using ContactsManagement.Business.Models;

namespace ContactsManagement.Business.Interfaces
{
    public interface IContactRepository
    {
        Task<IEnumerable<Contact>> GetAllAsync();

        Task<Contact?> GetByIdAsync(int id);

        Task<Contact?> GetByPhoneNumberAsync(string phoneNumber);

        Task CreateAsync(Contact contact);

        Task UpdateAsync(Contact contact);

        Task DeleteAsync(int id);

        Task<IEnumerable<Contact>> SearchAsync(string searchTerm);
    }
}
