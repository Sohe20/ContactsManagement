
using System.ComponentModel.DataAnnotations;

namespace ContactsManagement.Business.Models
{
    public class Contact
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن نام الزامی است.")]
        [StringLength(50, ErrorMessage = "نام نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
        public required string FirstName { get; set; }

        [StringLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
        public string? LastName { get; set; }

        [Required(ErrorMessage = "شماره موبایل الزامی است.")]
        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "شماره موبایل باید دقیقاً ۱۱ رقم باشد.")]
        [RegularExpression(@"^09\d{9}$",
            ErrorMessage = "شماره موبایل باید ۱۱ رقم و با 09 شروع شود.")]
        public required string PhoneNumber { get; set; }

        [StringLength(11, MinimumLength = 11,
            ErrorMessage = "شماره جایگزین باید دقیقاً ۱۱ رقم باشد.")]
        [RegularExpression(@"^09\d{9}$",
            ErrorMessage = "شماره جایگزین باید ۱۱ رقم و با 09 شروع شود.")]
        public string? AlternativePhone { get; set; }

        [EmailAddress(ErrorMessage = "فرمت ایمیل معتبر نیست.")]
        [StringLength(254, ErrorMessage = "ایمیل نمی‌تواند بیشتر از ۲۵۴ کاراکتر باشد.")]
        public string? Email { get; set; }

        [StringLength(300, ErrorMessage = "آدرس نمی‌تواند بیشتر از ۳۰۰ کاراکتر باشد.")]
        public string? Address { get; set; }

        [StringLength(500, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد.")]
        public string? Description { get; set; }
    }
}
