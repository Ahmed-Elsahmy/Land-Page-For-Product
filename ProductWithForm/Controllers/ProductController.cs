using Microsoft.AspNetCore.Mvc;
using ProductWithForm.Models;
using ProductWithForm.Services;

namespace ProductWithForm.Controllers
{
    public class ProductController : Controller
    {
        private readonly GoogleSheetsService _sheetsService;

        public ProductController(GoogleSheetsService sheetsService)
        {
            _sheetsService = sheetsService;
        }
               
        public IActionResult Index()
        {
            var product = new Product
            {
                Name = "HCS350 MAX Projector + Game",
                ImageUrl = "Images/laptop.jpeg",
                Price = 3999,
                Description = "Projector + Game With 1080 P Quality"
            };
            var viewModel = new ProductIndexViewModel
            {
                Product = product,
                OrderFormData = new OrderForm { ProductName = product.Name } // نمرر اسم المنتج للفورم
            };

            return View(viewModel);
        }
       
        [HttpPost]
        public async Task<IActionResult> Order([Bind(Prefix = "OrderFormData")] OrderForm request)
        {
            // الآن، 'request' هو بيانات الفورم مباشرةً، ولا يوجد شيء اسمه model.Product هنا
            // ولا حاجة لكتابة: var request = model.OrderFormData;

            // ModelState سيتحقق الآن من 'request' مباشرة
            if (ModelState.IsValid)
            {
                  if(request.Quantity == 1)
                {
                    request.TotalPrice = 4299m;
                }
                  else
                {
                    request.TotalPrice = 7999m;
                }
                await _sheetsService.AddOrderAsync(
                    request.ProductName,
                    request.CustName,
                    request.PhoneNumber,
                    request.WhatsApp,
                    request.Governorate,
                    request.Reagon,
                    request.Address,
                    request.Quantity,
                    request.TotalPrice
                );

                TempData["Success"] = "✅ تم تسجيل طلبك بنجاح وسنتواصل معك قريبًا!";
                return RedirectToAction("Index");
            }

            // ❌ في حالة فشل التحقق، يجب أن نعيد بناء الـ ViewModel الكامل
            // تمامًا كما نفعل في دالة Index() GET
            var product = new Product
            {
                Name = "HCS350 MAX Projector + Game",
                Price = 3999,
                Description = "Projector + Game With 1080 P Quality" // يفضل إضافة كل البيانات
            };

            var viewModel = new ProductIndexViewModel
            {
                Product = product,
                OrderFormData = request // 'request' يحتوي على البيانات التي أدخلها المستخدم مع الأخطاء
            };

            ViewData["ShowForm"] = true;

            // أعد المستخدم لنفس صفحة Index مع الـ ViewModel الكامل لعرض الأخطاء والبيانات
            return View("Index", viewModel);
        }
    }
}
