using Microsoft.ML;
using SalesAIChatbot.Models;
using SalesAIChatbot.Data;

namespace SalesAIChatbot.Services
{
    public class ChatService
    {
        private readonly AppDbContext _context;
        private readonly PredictionEngine<IntentData, IntentPrediction> _engine;

        private readonly Dictionary<string, Func<int?, string>> _intentHandlers;

        public ChatService(AppDbContext context)
        {
            _context = context;

            var ml = new MLContext();
            var model = ml.Model.Load("MLModel/model.zip", out var schema);

            _engine = ml.Model.CreatePredictionEngine<IntentData, IntentPrediction>(model);

            _intentHandlers = new Dictionary<string, Func<int?, string>>
            {
                { "PriceQuery", GetHighestPrice },
                { "StockQuery", GetTotalStock },
                { "MarketplaceQuery", GetMarketplaces },
                { "ProductQuery", GetProducts },
                { "ConditionQuery", GetConditions },
                { "HandlingQuery", GetHandlingTime },
                { "CurrencyQuery", GetCurrency },
                { "SellerQuery", GetSellers },
                { "HighestPriceQuery", GetHighestPriceProduct },
                { "LowestPriceQuery", GetLowestPriceProduct },
                { "TotalProductQuery", GetTotalProducts },

                { "CustomerQuery", GetCustomers },
                { "CustomerProductQuery", GetCustomerProducts },
                { "CustomerStockQuery", GetCustomerStock },
                { "CustomerSpendingQuery", GetCustomerSpending }
            };
        }

        public string Ask(string question)
        {
            var prediction = _engine.Predict(new IntentData
            {
                Question = question
            });

            int? customerId = ExtractCustomerId(question);

            if (_intentHandlers.TryGetValue(prediction.Intent, out var handler))
            {
                return handler(customerId);
            }

            return "Sorry, I couldn't understand the question.";
        }

        private int? ExtractCustomerId(string question)
        {
            var words = question.Split(' ');

            foreach (var word in words)
            {
                if (int.TryParse(word, out int id))
                    return id;
            }

            return null;
        }

        private string GetHighestPrice(int? customerId)
        {
            var price = _context.SalesRecords.Max(x => x.SellerPrice);

            return $"Highest Seller Price: {price}";
        }

        private string GetTotalStock(int? customerId)
        {
            var stock = _context.SalesRecords.Sum(x => x.AvailableQuantity);

            return $"Total Available Stock: {stock}";
        }

        private string GetMarketplaces(int? customerId)
        {
            var markets = _context.SalesRecords
                .Select(x => x.MarketPlaceName)
                .Distinct()
                .ToList();

            return "Marketplaces: " + string.Join(", ", markets);
        }

        private string GetProducts(int? customerId)
        {
            var products = _context.SalesRecords
                .Select(x => x.ItemTitle)
                .Distinct()
                .Take(5)
                .ToList();

            return "Products: " + string.Join(", ", products);
        }

        private string GetConditions(int? customerId)
        {
            var cond = _context.SalesRecords
                .Select(x => x.ItemCondition)
                .Distinct()
                .ToList();

            return "Item Conditions: " + string.Join(", ", cond);
        }

        private string GetHandlingTime(int? customerId)
        {
            var time = _context.SalesRecords
                .Average(x => x.HandlingTime);

            return $"Average Handling Time: {time}";
        }

        private string GetCurrency(int? customerId)
        {
            var currency = _context.SalesRecords
                .Select(x => x.CurrencyCode)
                .Distinct()
                .FirstOrDefault();

            return $"Currency Used: {currency}";
        }

        private string GetSellers(int? customerId)
        {
            var sellers = _context.SalesRecords
                .Select(x => x.SellerP)
                .Distinct()
                .Take(5)
                .ToList();

            return "Sellers: " + string.Join(", ", sellers);
        }

        private string GetHighestPriceProduct(int? customerId)
        {
            var product = _context.SalesRecords
                .OrderByDescending(x => x.SellerPrice)
                .FirstOrDefault();

            if (product == null)
                return "No product found.";

            return $"Highest Price Product: {product.ItemTitle} - {product.SellerPrice}";
        }

        private string GetLowestPriceProduct(int? customerId)
        {
            var product = _context.SalesRecords
                .OrderBy(x => x.SellerPrice)
                .FirstOrDefault();

            if (product == null)
                return "No product found.";

            return $"Lowest Price Product: {product.ItemTitle} - {product.SellerPrice}";
        }

        private string GetTotalProducts(int? customerId)
        {
            var count = _context.SalesRecords.Count();

            return $"Total Products: {count}";
        }

        private string GetCustomers(int? customerId)
        {
            var customers = _context.SalesRecords
                .Select(x => x.CustomerId)
                .Distinct()
                .Take(10)
                .ToList();

            return "Customers: " + string.Join(", ", customers);
        }

        private string GetCustomerProducts(int? customerId)
        {
            if (customerId == null)
                return "Please specify a customer id.";

            var products = _context.SalesRecords
                .Where(x => x.CustomerId == customerId)
                .Select(x => x.ItemTitle)
                .Distinct()
                .ToList();

            return $"Customer {customerId} products: {string.Join(", ", products)}";
        }

        private string GetCustomerStock(int? customerId)
        {
            if (customerId == null)
                return "Please specify a customer id.";

            var stock = _context.SalesRecords
                .Where(x => x.CustomerId == customerId)
                .Sum(x => x.AvailableQuantity);

            return $"Customer {customerId} total stock: {stock}";
        }

        private string GetCustomerSpending(int? customerId)
        {
            if (customerId == null)
                return "Please specify a customer id.";

            var total = _context.SalesRecords
                .Where(x => x.CustomerId == customerId)
                .Sum(x => x.SellerPrice);

            return $"Customer {customerId} total spending: {total}";
        }
    }
}