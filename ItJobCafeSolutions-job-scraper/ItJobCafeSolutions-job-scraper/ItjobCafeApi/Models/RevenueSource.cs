using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class RevenueSource
    {
        public DateTime TransactionDate { get; set; }
        public int SourceId { get; set; }
        public Double Clickcost { get; set; }
        public Double actualmargin { get; set; }
        public string Source { get; set; }

    }

    public class ExpenseSources
    {
        public DateTime TransactionDate { get; set; }
        public int SourceId { get; set; }
        public Double Clickcost { get; set; }
        public Double Expense { get; set; }
        public string Source { get; set; }

    }

    public class TempSourceCharges
    {
        public DateTime TransactionDate { get; set; }
        public string Source { get; set; }
        public double Value { get; set; }

    }
}