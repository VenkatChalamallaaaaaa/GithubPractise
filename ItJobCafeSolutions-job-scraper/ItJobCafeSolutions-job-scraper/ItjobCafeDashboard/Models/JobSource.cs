using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
    public class JobSource
    {
        public int SourceId { get; set; }
        public string SourceName { get; set; }
        public int LiveJobs { get; set; }
        public int Yesterday { get; set; }
        public int Today { get; set; }
        public int Expiry { get; set; }
    }

    public class SourceModel
    {
        public DateTime TransactionDate { get; set; }
        public string Message { get; set; }
        public List<SourceDetail> SourceDetails { get; set; }
        public List<TrafficModel> TrafficDetails { get; set; }


    }

    public class SourceDetail
    {
        public int SourceId { get; set; }
        public string Source { get; set; }
        public double Cost { get; set; }
        public double ActualCost { get; set; }
    }


    public class TrafficModel
    {
        public string Source { get; set; }
        public string ShortName { get; set; }
        public double Cost { get; set; }
        public double Expense { get; set; }
    }

    public class RevenueSource
    {
        public DateTime TransactionDate { get; set; }
        public int source { get; set; }
        public Double Clickcost { get; set; }
        public Double actualmargin { get; set; }
        public string Source { get; set; }
        public Double Cost { get; set; }
        public int SourceId { get; set; }

    }

    public class TempSourceCharges
    {
        public DateTime TransactionDate { get; set; }
        public string Source { get; set; }
        public double Value { get; set; }

    }

}