using System;
using System.Collections.Generic;

namespace ItjobCafeApi.FeedsData.Entities
{
    public class JobLog
    {
        public string Source { get; set; }
        public int NoOfClicks { get; set; }
    }
    public class LogDetail
    {
        public string Ip { get; set; }
        public string Source { get; set; }
        public int JobSource { get; set; }
        public DateTime? ViewedDate { get; set; }
        public string Id { get; set; }
        public string notes { get; set; }
        public int StatusID { get; set; }
        public string Flag { get; set; }        
        public string Title { get; set; }
    }


    public class LoggerDetails
    {
        public string  LoggerId  {get;set;}
        public string JobBoard { get; set; }
        public int TotalUnique { get; set; }
        public int TotalExpiry { get; set; }
        public int TotalDuplicate { get; set; }
        public int TotalBot { get; set; }
        public double TotalRevenue { get; set; }
        public double GrandSpent { get; set; }
        public double TotalIncome { get; set; }
        public double ActualRevenue { get; set; }
        public double PayCost { get; set; }
        public List<SourceDetails> SourceList { get; set; }
    }



    public class SourceDetails
    {
        public string LoggerId { get; set; }
        public string Source { get; set; }
        public int UC { get; set; }
        public int Unique { get; set; }
        public int Expiry { get; set; }
        public int Duplicate { get; set; }
        public int Bot { get; set; }
        public int Others { get; set; }
        public string Flag { get; set; }
        public double ClickCost { get; set; }
        public double TotalSpent { get; set; }
        public double Margin { get; set; }
        public double Income { get; set; }
        public double Revenue { get; set; }
        public double ActualSpent { get; set; }
        public string JobBoard { get; set; }
        public int clicktype { get; set; }

    }

    public class SourceGroup
    {
        public string TrafficSource { get; set; }
        public List<SourceDetails> SourceList { get; set; }
    }


    public class CpcReport
    { 
       public string jobboard { get; set; }
        public string source { get; set; }
        public string cpc { get; set; }
        public double total { get; set; }
        public string count { get; set; }

    }

    public class ClickReport
    {
        public string jobboard { get; set; }
        public string source { get; set; }
        public int U { get; set; }
        public int B { get; set; }
        public int D { get; set; }
        public int Total { get; set; }

    }


}