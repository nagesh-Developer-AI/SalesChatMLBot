using OfficeOpenXml;
using SalesAIChatbot.Data;
using SalesAIChatbot.Models;

namespace SalesAIChatbot.Services
{
    public class ExcelService
    {
        private readonly AppDbContext _context;

        public ExcelService(AppDbContext context)
        {
            _context = context;
        }

        private float ParseFloat(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "NULL")
                return 0;

            float.TryParse(value, out float result);
            return result;
        }

        private int ParseInt(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value == "NULL")
                return 0;

            int.TryParse(value, out int result);
            return result;
        }

        public void ImportExcel(string path)
        {
            ExcelPackage.License.SetNonCommercialPersonal("SalesAIChatbot");

            using var package = new ExcelPackage(new FileInfo(path));

            var sheet = package.Workbook.Worksheets[0];

            int rows = sheet.Dimension.Rows;

            for (int i = 2; i <= rows; i++)
            {
                var record = new SalesRecord
                {
                   // Id = ParseInt(sheet.Cells[i, 1].Text),
                    CustomerId = ParseInt(sheet.Cells[i, 2].Text),
                    SellerP = sheet.Cells[i, 3].Text,
                    ItemS = sheet.Cells[i, 4].Text,
                    ItemTitle = sheet.Cells[i, 5].Text,
                    ItemDetails = sheet.Cells[i, 6].Text,
                    SellerPrice = ParseFloat(sheet.Cells[i, 7].Text),
                    AvailableQuantity = ParseInt(sheet.Cells[i, 8].Text),
                    KickProductPrice = ParseFloat(sheet.Cells[i, 9].Text),
                    MPPrecent = ParseFloat(sheet.Cells[i, 10].Text),
                    MPExtraPrecent = ParseFloat(sheet.Cells[i, 11].Text),
                    MinSellerPrice = ParseFloat(sheet.Cells[i, 12].Text),
                    LiveSellerPrice = ParseFloat(sheet.Cells[i, 13].Text),
                    CurrencyCode = sheet.Cells[i, 14].Text,
                    CompetitorPriceDiff = ParseFloat(sheet.Cells[i, 15].Text),
                    Status = sheet.Cells[i, 16].Text,
                    LiveQuantity = ParseInt(sheet.Cells[i, 17].Text),
                    MarketPlaceName = sheet.Cells[i, 18].Text,
                    HandlingTime = ParseInt(sheet.Cells[i, 19].Text),
                    ItemCondition = sheet.Cells[i, 20].Text
                };

                _context.SalesRecords.Add(record);
            }

            _context.SaveChanges();
        }
    }
}