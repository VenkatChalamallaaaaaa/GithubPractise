using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard.Models
{
    public class JobBoardModel
    {

        public string Source { get; set; }
        public int PreActive { get; set; }
        public int CurrentAtive { get; set; }
        public int PreExp { get; set; }
        public int CurrentExp { get; set; }

        public int SourceId { get; set; }

    }

    public class Glogger
    { 
     public List<LoggerDetails> loggerDetails = new List<LoggerDetails>();
     public List<sourcelist> sourcelist = new List<sourcelist>();
     public int totalclicks {  get; set; }
        public int totalbot { get; set; }
        public int totalduplicate { get; set; }
        public int totalexpiry { get; set; }

    }

    public class sourcelist
    { 
      public string source { get; set; }
      public int tclicks { get; set; }
      
    
    }
    public class LoggerDetails
    {

       
        public string JobBoard { get; set; }
        public List<SourceDetails> SourceList { get; set; }
        public int TotalUnique { get; set; }
        public int TotalExpiry { get; set; }
        public int TotalDuplicate { get; set; }
        public int TotalBot { get; set; }
        public double TotalRevenue { get; set; }
        public double TotalSpent { get; set; }
        public double TotalIncome { get; set; }
        public double PayCost { get; set; }
        public double GrandSpent { get; set; }
        public double ActualRevenue { get; set; }
        public string strTotalRevenue { get; set; }


    }

    public class SourceDetails
    {
        public string Source { get; set; }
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
        public string strMargin { get; set; }
        public string JobBoard { get; set; }
        public double ActualSpent { get; set; }
    }

    public class SourceGroup
    {
        public string TrafficSource { get; set; }
        public List<SourceDetails> SourceList { get; set; }

        public int totalUnique { get; set; }
        public int totalExpiry { get; set; }
        public int totalDuplicate { get; set; }

        public int totalBot { get; set; }
    }


}


