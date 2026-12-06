using System.ComponentModel.DataAnnotations;



namespace ContactsManagement.Web.Models.ViewModels
{
    public class ContactViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "وارد کردن نام الزامی است.")]
        [StringLength(50,ErrorMessage = "نام نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
        [Display(Name = "نام")]
        public string FirstName { get; set; } = string.Empty;


        [Required(ErrorMessage = "وارد کردن نام خانوادگی الزامی است.")]
        [StringLength(50, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از ۵۰ کاراکتر باشد.")]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "وارد کردن شماره تلفن الزامی است.")]
        [Phone(ErrorMessage = "شماره تلفن معتبر نیست.")]
        [Display(Name = "شماره تلفن")]
        public string PhoneNumber { get; set; } = string.Empty;


        [EmailAddress(ErrorMessage = "ایمیل معتبر نیست.")]
        [Display(Name = "ایمیل")]
        public string? Email { get; set; }

        [Display(Name = "آدرس")]
        public string? Address { get; set; }



    }
}
