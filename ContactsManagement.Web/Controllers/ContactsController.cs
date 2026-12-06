using ContactsManagement.Business.Interfaces;
using Microsoft.AspNetCore.Mvc;




namespace ContactsManagement.Web.Controllers
{
    public class ContactsController : Controller
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
