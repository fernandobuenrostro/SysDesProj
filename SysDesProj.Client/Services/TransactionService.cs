using System;
using System.Collections.Generic;
using System.Linq;
using SysDesProj.Client.Models;

namespace SysDesProj.Client.Services
{
    public class TransactionService
    {
        private readonly List<Transaction> _transactions;

        public TransactionService()
        {
            _transactions = GenerateMockTransactions();
        }

        public IEnumerable<Transaction> GetTransactions(DateTime start, DateTime end)
        {
            return _transactions.Where(t => t.Date.Date >= start.Date && t.Date.Date <= end.Date).OrderByDescending(t => t.Date);
        }

        public IEnumerable<string> GetCategories() => _transactions.Select(t => t.Category).Distinct().OrderBy(c => c);

        public IEnumerable<Transaction> All() => _transactions;

        private List<Transaction> GenerateMockTransactions()
        {
            var list = new List<Transaction>();
            var now = DateTime.Today;
            var rnd = new Random(123);

            // Create 20 transactions across 4 months
            var merchants = new[] { "Office Depot", "Whole Foods", "Amazon", "Delta Airlines", "Airbnb", "Target", "Exxon", "Starbucks", "Local Hardware", "Charity Org", "Consulting Co" };
            var categories = new[] { "Office Supplies", "Groceries", "Equipment", "Travel", "Lodging", "Retail", "Fuel", "Meals", "Maintenance", "Donations", "Services" };

            for (int i = 0; i < 20; i++)
            {
                var daysAgo = rnd.Next(0, 120);
                var date = now.AddDays(-daysAgo);
                var idx = rnd.Next(merchants.Length);
                var amount = Math.Round((decimal)(rnd.NextDouble() * 900 + 10), 2);
                var category = categories[idx];
                var merchant = merchants[idx];
                var deductible = category == "Office Supplies" || category == "Equipment" || category == "Travel" || category == "Lodging" || category == "Donations" || category == "Services";

                list.Add(new Transaction
                {
                    Date = date,
                    Merchant = merchant,
                    Amount = amount,
                    Category = category,
                    IsTaxDeductible = deductible
                });
            }

            return list.OrderByDescending(t => t.Date).ToList();
        }
    }
}
