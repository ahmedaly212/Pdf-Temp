using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal? Balance { get; set; }
        public decimal? Deposite { get; set; }
        public decimal? Withdrawal { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
    }
}
