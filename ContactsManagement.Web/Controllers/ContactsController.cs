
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

        // Create Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "اطلاعات فرم معتبر نیست.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _contactService.CreateAsync(contact);

                TempData["SuccessMessage"] =
                    "مخاطب با موفقیت ثبت شد.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    ex.InnerException?.Message ?? ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Edit Contact - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);

            if (contact == null)
            {
                return NotFound();
            }

            return View(contact);
        }

        // Edit Contact - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Contact contact)
        {
            if (id != contact.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(contact);
            }

            var existingContact =
                await _contactService.GetByIdAsync(id);

            if (existingContact == null)
            {
                return NotFound();
            }

            existingContact.FirstName = contact.FirstName;
            existingContact.LastName = contact.LastName;
            existingContact.PhoneNumber = contact.PhoneNumber;
            existingContact.Email = contact.Email;
            existingContact.Address = contact.Address;

            await _contactService.UpdateAsync(existingContact);

            TempData["SuccessMessage"] =
                "اطلاعات مخاطب با موفقیت ویرایش شد.";

            return RedirectToAction(nameof(Index));
        }
    }
}
