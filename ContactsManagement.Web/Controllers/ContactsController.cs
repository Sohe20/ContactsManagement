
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

        // Contacts List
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
                TempData["ErrorMessage"] =
                    "اطلاعات وارد شده معتبر نیست. لطفاً نام، شماره موبایل و ایمیل را بررسی کنید.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _contactService.CreateAsync(contact);

                TempData["SuccessMessage"] =
                    "مخاطب با موفقیت ثبت شد.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "خطا در ثبت مخاطب. لطفاً دوباره تلاش کنید.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Get Contact Details for Edit Modal
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);

            if (contact == null)
            {
                return NotFound();
            }

            return Json(contact);
        }

        // Edit Contact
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
                TempData["ErrorMessage"] =
                    "اطلاعات وارد شده معتبر نیست. لطفاً فیلدها را بررسی کنید.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var existingContact =
                    await _contactService.GetByIdAsync(id);

                if (existingContact == null)
                {
                    TempData["ErrorMessage"] =
                        "مخاطب موردنظر پیدا نشد.";

                    return RedirectToAction(nameof(Index));
                }

                existingContact.FirstName = contact.FirstName;
                existingContact.LastName = contact.LastName;
                existingContact.PhoneNumber = contact.PhoneNumber;
                existingContact.AlternativePhone = contact.AlternativePhone;
                existingContact.Email = contact.Email;
                existingContact.Address = contact.Address;
                existingContact.Description = contact.Description;

                await _contactService.UpdateAsync(existingContact);

                TempData["SuccessMessage"] =
                    "اطلاعات مخاطب با موفقیت ویرایش شد.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "خطا در ویرایش مخاطب.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Delete Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var contact = await _contactService.GetByIdAsync(id);

                if (contact == null)
                {
                    TempData["ErrorMessage"] =
                        "مخاطب موردنظر پیدا نشد.";

                    return RedirectToAction(nameof(Index));
                }

                await _contactService.DeleteAsync(id);

                TempData["SuccessMessage"] =
                    "مخاطب با موفقیت حذف شد.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "خطا در حذف مخاطب.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
