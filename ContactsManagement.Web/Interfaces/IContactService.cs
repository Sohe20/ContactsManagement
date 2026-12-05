
using ContactsManagement.Web.Models;
using System.Collections.Generic;
using System.Threading.Tasks;




namespace ContactsManagement.Web.Interfaces
{
    public interface IContactService
    {
        Task<IEnumerable<Contact>> GetAllAsync();

        Task<Contact?> GetByIdAsync(int id);

        Task CreateAsync(Contact contact);

        Task UpdateAsync(Contact contact);


        Task DeleteAsync(int id);


        Task<IEnumerable<Contact>> SearchAsync(string searchTerm);
    }
}
