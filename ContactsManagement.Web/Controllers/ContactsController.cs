using ContactsManagement.Business.Models;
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

        public async Task<IActionResult> Index()
        {
            var contacts = await _contactService.GetAllAsync();
            return View(contacts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            Console.WriteLine("Create Action Called!");

            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState Is Invalid!");

                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine(
                            $"{item.Key}: {error.ErrorMessage}"
                        );
                    }
                }

                TempData["ErrorMessage"] = "اطلاعات فرم معتبر نیست.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                Console.WriteLine("ModelState Is Valid!");

                await _contactService.CreateAsync(contact);

                Console.WriteLine("Contact Saved Successfully!");

                TempData["SuccessMessage"] = "مخاطب با موفقیت ثبت شد.";
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                TempData["ErrorMessage"] = ex.InnerException?.Message ?? ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
