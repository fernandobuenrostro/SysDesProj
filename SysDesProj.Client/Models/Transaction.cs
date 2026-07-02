using System;

namespace SysDesProj.Client.Models
{
    public class Transaction
    {
        public DateTime Date { get; set; }
        public string Merchant { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public bool IsTaxDeductible { get; set; }
    }
}
