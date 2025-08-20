using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace ProductWithForm.Services
{
    public class GoogleSheetsService
    {
        private readonly SheetsService _service;
        private readonly string _spreadsheetId;

        public GoogleSheetsService(IWebHostEnvironment env)
        {
            // مسار credentials.json
            string credPath = Path.Combine(env.ContentRootPath, "App_Data", "credentials.json");

            using var stream = new FileStream(credPath, FileMode.Open, FileAccess.Read);
            var credential = GoogleCredential.FromStream(stream)
                                             .CreateScoped(SheetsService.Scope.Spreadsheets);

            _service = new SheetsService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = "Smarkting Orders"
            });

            _spreadsheetId = "1laNmzAhUHJpkm-DTqzn0fsZxZNZ7S-Du2-_m7WFDYc8";
        }
       
        public async Task AddOrderAsync(
            string productName,
            string customerName,
            string phone,
            string whatsapp,
            string government,
            string reagon, 
            string address,
            int quantity,
            decimal totalPrice)
        {
            var range = "leads!A:N"; 
            var status = "جديد"; // Assuming you want to set the status to "جديد" (New) by default
            var OrderDetails = "";
            if (quantity == 1)
            {
                OrderDetails = "بروجكيتور واحد بسعر 3999 جنيه";
            }
            else
            {
                OrderDetails=" جهازين بروجيكتور بسعر 7999 جنيه";
            }
            var values = new List<IList<object>>
            {
                new List<object> {
                   DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                       customerName,
                     $"'{phone}",
                     $"'{whatsapp}",
                     government,
                     reagon,
                    address,
                    OrderDetails,
                    quantity.ToString(),
                    totalPrice,
                    productName,
                    status,
                    "",
                    "Landing Page"
                }
            };

            var valueRange = new ValueRange { Values = values };

            var appendRequest = _service.Spreadsheets.Values.Append(valueRange, _spreadsheetId, range);
            appendRequest.ValueInputOption = SpreadsheetsResource.ValuesResource.AppendRequest.ValueInputOptionEnum.USERENTERED;
            await appendRequest.ExecuteAsync();
        }
    }
}
