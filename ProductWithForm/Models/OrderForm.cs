using System.ComponentModel.DataAnnotations; // <-- تأكد من إضافة هذا السطر

namespace ProductWithForm.Models
{
    public class OrderForm
    {
        public string ProductName { get; set; }

        [Required(ErrorMessage = "الاسم الكامل مطلوب.")]
        [Display(Name = "الاسم بالكامل")]
        public string CustName { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب.")]
        [Display(Name = "رقم الهاتف الأساسي")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "رقم الواتساب مطلوب.")]
        [Display(Name = "رقم الواتساب مطلوب ")]
        public string WhatsApp { get; set; } // بما أنه اختياري، لا نضع Required

        [Required(ErrorMessage = "يجب اختيار المحافظة.")]
        [Display(Name = "المحافظة")]
        public string Governorate { get; set; }
        public string Reagon { get; set; } // هذا اختياري، لذا لا نضع Required

        [Required(ErrorMessage = "العنوان بالتفصيل مطلوب.")]
        [Display(Name = "العنوان بالتفصيل")]
        public string Address { get; set; }

        public int Quantity { get; set; }      

        public decimal TotalPrice { get; set; }


    }
}