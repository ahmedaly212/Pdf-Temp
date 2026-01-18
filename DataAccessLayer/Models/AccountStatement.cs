using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Models
{
    public class AccountStatement
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string AccountNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime PeriodFrom { get; set; }
        public DateTime PeriodTo { get; set; }
        public decimal OpeningBalance { get; set; }
        public decimal ClosingBalance { get; set; }
        public decimal TotalDeposits { get; set; }
        public decimal TotalWithdrawals { get; set; }
        public List<Transaction> Transactions { get; set; }
    }
}
