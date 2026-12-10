
using System.ComponentModel.DataAnnotations;

namespace ContactsManagement.Web.Models.ViewModels
{
    public class ContactViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن نام الزامی است.")]
        [StringLength(50, ErrorMessage = "نام نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
        [Display(Name = "نام")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
        [Display(Name = "نام خانوادگی")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "وارد کردن شماره موبایل الزامی است.")]
        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "شماره موبایل باید دقیقاً ۱۱ رقم باشد.")]
        [RegularExpression(@"^09\d{9}$",
            ErrorMessage = "شماره موبایل باید ۱۱ رقم و با 09 شروع شود.")]
        [Display(Name = "شماره موبایل")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "شماره جایگزین باید دقیقاً ۱۱ رقم باشد.")]
        [RegularExpression(@"^09\d{9}$",
            ErrorMessage = "شماره جایگزین باید ۱۱ رقم و با 09 شروع شود.")]
        [Display(Name = "شماره موبایل جایگزین")]
        public string? AlternativePhone { get; set; }

        [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
        [StringLength(254, ErrorMessage = "ایمیل نمی‌تواند بیشتر از ۲۵۴ کاراکتر باشد.")]
        [Display(Name = "ایمیل")]
        public string? Email { get; set; }

        [StringLength(300, ErrorMessage = "آدرس نمی‌تواند بیشتر از ۳۰۰ کاراکتر باشد.")]
        [Display(Name = "آدرس")]
        public string? Address { get; set; }

        [StringLength(500, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.")]
        [Display(Name = "توضیحات")]
        public string? Description { get; set; }
    }
}
