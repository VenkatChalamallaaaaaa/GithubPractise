using ItjobCafeApi.FeedsData.Entities;
using ItjobCafeApi.FeedsData.Repositories;
using ItjobCafeApi.Helper;
using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Threading.Tasks;
using System.Web;
using static System.Net.Mime.MediaTypeNames;

namespace ItjobCafeApi.Providers
{

    public class DashBoardProvider : IDashBoardProvider
    {
        private IDashBoardRepository _repo;
        public DashBoardProvider(IDashBoardRepository repo)
        {
            _repo = repo;

        }

        public List<DailyReportModel> GetDailyReports(string Month, string Source)
        { 
           List<DailyReportModel> model=new List<DailyReportModel>();
          var report= _repo.DailyReport(Month, Source);
            foreach (var item in report.Result)
            { 
              model.Add(item);
            }
            return model;

        
        }
        public List<JobStats> GetLiveJobs()
        {
            List<JobStats> stats = new List<JobStats>();
            var sourcelist = GlobalValuesClass.GetSources();
            var liveJobs = _repo.GetLiveJobs().Result;

            if (liveJobs != null)
            {

                foreach (var source in sourcelist)
                {
                    JobStats jobstatus = new JobStats();

                    var ActiveJobs = liveJobs.FirstOrDefault(x => x.SourceId == source.SourceId && x.Day == 9);
                    var TodayJobs = liveJobs.FirstOrDefault(x => x.SourceId == source.SourceId && x.Day == 8);
                    var TodayExp = liveJobs.FirstOrDefault(x => x.SourceId == source.SourceId && x.Day == 0);
                    var PreExp = liveJobs.FirstOrDefault(x => x.SourceId == source.SourceId && x.Day == 1);

                    jobstatus.Source = source.Source;
                    jobstatus.PreActive = ActiveJobs != null ? ActiveJobs.Count : 0;
                    jobstatus.CurrentAtive = TodayJobs != null ? TodayJobs.Count : 0;
                    jobstatus.PreExp = PreExp != null ? PreExp.Count : 0;
                    jobstatus.CurrentExp = TodayExp != null ? TodayExp.Count : 0;
                    jobstatus.SourceId = source.SourceId;
                    if (jobstatus.PreActive != 0)
                        stats.Add(jobstatus);
                }

            }


            return stats;
        }

        public List<JobsClickModel> GetDetailClickInformation()
        {
            var clicksList = new List<JobsClickModel>();
            var currentLiveAlerts = _repo.GetCurrentClicks().Result;
            var previousDayAlerts = _repo.GetPreviousDayClicks().Result;
            var ExpiryClicks = _repo.GetCurrentExpiryClicks().Result;
            foreach (var item in currentLiveAlerts)
            {
                clicksList.Add(new JobsClickModel() { Source = item.Source, NoOfClicks = item.NoOfClicks });
            }
            foreach (var item in previousDayAlerts)
            {
                if (!clicksList.Any(x => x.Source == item.Source))
                {
                    clicksList.Add(new JobsClickModel() { Source = item.Source, PredayClicks = item.NoOfClicks });
                }
            }

            foreach (var pitem in previousDayAlerts)
            {
                foreach (var item in clicksList)
                {
                    if (pitem.Source == item.Source)
                    {
                        item.PredayClicks = pitem.NoOfClicks;
                    }
                }

            }

            foreach (var eitem in ExpiryClicks)
            {
                foreach (var item in clicksList)
                {
                    if (eitem.Source == item.Source)
                    {
                        item.ExpClicks = eitem.NoOfClicks;
                    }
                }

            }

            return clicksList;
        }

        public List<SourceGroup> GetJobsClicksInformation(string day)
        {
            var resultGroup = GetJobLogDetails(day).Result;
            List<SourceDetails> sourceDetails = new List<SourceDetails>();
            foreach (var itemgroup in resultGroup)
            {
                var JobBoardName = itemgroup.JobBoard;
                foreach (var item in itemgroup.SourceList)
                {
                    sourceDetails.Add(new SourceDetails()
                    {
                        JobBoard = JobBoardName,
                        Bot = item.Bot,
                        ClickCost = item.ClickCost,
                        Duplicate = item.Duplicate,
                        Expiry = item.Expiry,
                        Flag = item.Flag,
                        Income = item.Income,
                        Margin = item.Margin,
                        Others = item.Others,
                        Revenue = item.Revenue,
                        Source = item.Source,
                        TotalSpent = item.TotalSpent,
                        Unique = item.Unique

                    });
                }
            }


            var GroupSource =
            from source in sourceDetails
            group source by source.Source into g
            select g;

            List<SourceGroup> sglist = new List<SourceGroup>();
            foreach (var item in GroupSource)
            {
                var key = item.Key;
                var value = item.ToList();
                sglist.Add(new SourceGroup()
                {
                    TrafficSource = key,
                    SourceList = value
                });
            }
            return sglist;
        }

        public List<RevenueSource> RevenueSources(string day)
        {
            return _repo.GetSourceMargins(day).Result.ToList();
        }

        public List<TrafficModel> GetTrafficModels(string day)
        {
            return _repo.GetTrafficCharges(day).Result.ToList();
        }
        public List<LogDetail> GetLogDetails(string day)
        {
           return _repo.GetLogDetails(day).Result.ToList();
        }

    


        public List<LoggerDetails> GetCommonLogDetails(string day)
        {
            List<LoggerDetails> loggerDetail = new List<LoggerDetails>();

            try
            {

                var jobslog = _repo.GetLogDetails(day).Result;
                var blockIps = _repo.GetBlockIps().Result;
                var traffic = _repo.GetTrafficCharges(day).Result;

                var margins = _repo.GetSourceMargins(day).Result;

                //if (traffic != null)
                //{
                //    foreach (var item in traffic)
                //    {
                //        int count = 0;
                //        if (item.Cost == 0)
                //        {
                //            if (count > 4)
                //            {
                //                count = count + 1;
                //            }
                //            else
                //            {


                //        }
                //    }
                //}



                foreach (var itemSource in GlobalValuesClass.GetSources())
                {
                    var sourcelist = jobslog.Where(x => x.JobSource == itemSource.SourceId);

                    if (sourcelist != null)
                    {
                        foreach (var bl in sourcelist)
                        {
                            if (blockIps.Any(x => x.ToString() == bl.Ip))
                            {
                                bl.Flag = "B";
                            }
                        }


                        var logger = new LoggerDetails();



                        double Margin = 0.0;
                        var margin = margins.FirstOrDefault(x => x.SourceId == itemSource.SourceId);
                        if (margin != null)
                        {
                            logger.PayCost = margin.Clickcost;
                            Margin = margin.Clickcost;
                        }
                        logger.JobBoard = itemSource.Source;
                        var GroupSource =
                        from source in sourcelist
                        group source by source.Source into g
                        select g;
                        logger.SourceList = new List<SourceDetails>();
                        var totalRevenue = 0.0;
                        var totalIncome = 0.0;
                        var totalExpense = 0.0;
                        var totalUnique = 0;
                        var totalexp = 0;
                        foreach (var item in GroupSource)
                        {
                            var loginfo = new SourceDetails();

                            loginfo.Source = item.Key;
                            double cost = 0.0;
                            string searchKey = item.Key;
                            //if (item.Key == "CRB1" || item.Key == "CRB2" || item.Key == "CRB3")
                            //{
                            //    searchKey = "CRB";
                            //}
                            //if (item.Key == "Zip1" || item.Key == "Zip2" || item.Key == "Zip3")
                            //{
                            //    searchKey = "Zip";
                            //}

                            var clickCost = traffic.FirstOrDefault(x => x.ShortName.Trim().ToLower() == searchKey.ToLower());
                            if (clickCost != null)
                            {
                                cost = clickCost.Cost;
                            }

                            var SourceRecords = sourcelist.Where(x => x.Source == item.Key);
                            var sourceCount = SourceRecords.Count();

                            var UniqueClicks = SourceRecords.Where(x => x.notes == "Direct-Click" && x.Flag != "B").Select(item1 => new { item1.Ip }).Distinct();

                            foreach (var item1 in SourceRecords)
                            {
                                if (UniqueClicks.Any(x => x.Ip == item1.Ip))
                                {
                                    item1.Flag = "U";
                                }
                            }

                            var Expiryclicks = SourceRecords.Where(x => (x.Flag != "U") && x.Flag != "B");
                            foreach (var exp3 in SourceRecords)
                            {
                                if (Expiryclicks.Any(x => x.Ip == exp3.Ip))
                                {
                                    exp3.Flag = "E";
                                }
                            }

                            //var GroupBySourceResult = from MyObjs in SourceRecords.Where(x => x.Flag != "B")
                            //                          group MyObjs by new { MyObjs.Ip } into g
                            //                          select new { g.Key.Ip, count = g.Count() };

                            var GroupBySourceResult = from MyObjs in SourceRecords
                                                      group MyObjs by new { MyObjs.Ip } into g
                                                      select new { g.Key.Ip, count = g.Count() };


                            var DuplicateIpsInSource = GroupBySourceResult.Where(x => x.count > 1);
                            var BotClicks = GroupBySourceResult.Where(x => x.count > 2);
                            foreach (var src in SourceRecords)
                            {
                                if (BotClicks.Any(X => X.Ip == src.Ip))
                                {
                                    src.Flag = "B";
                                }
                            }

                            List<string> duplicates = new List<string>();

                            foreach (var item1 in SourceRecords.OrderBy(x => x.Ip).ThenBy(x => x.ViewedDate))
                            {

                                if (item1.Flag != "B")
                                {

                                    if (DuplicateIpsInSource.Any(x => x.Ip == item1.Ip))
                                    {
                                        if (duplicates.Contains(item1.Ip))
                                        {
                                            item1.Flag = "D";

                                        }
                                        else
                                        {
                                            item1.Flag = "U";
                                            duplicates.Add(item1.Ip);
                                        }
                                    }
                                }
                            }
                            var BotClicks1 = SourceRecords.Where(x => x.Flag == "B").Count();
                            var uniqueClicks = SourceRecords.Where(x => x.Flag == "U").Count();
                            var ExpiryClicks = SourceRecords.Where(x => x.Flag == "E").Count();
                            var duplicate = SourceRecords.Where(x => x.Flag == "D").Count();

                            //  var duplicateUnique= SourceRecords.Where(x => x.Flag == "D").Select(x => x.Ip).Distinct().Count();

                            var ChargableClciks = (uniqueClicks + ExpiryClicks);
                            var spent = ChargableClciks * cost;


                            loginfo.Bot = BotClicks1;
                            loginfo.Unique = uniqueClicks;
                            loginfo.Expiry = ExpiryClicks;
                            loginfo.Duplicate = duplicate;
                            loginfo.Source = item.Key;
                            loginfo.TotalSpent = spent;
                            loginfo.ClickCost = cost;
                            loginfo.Margin = Margin;
                            loginfo.Income = loginfo.Unique * Margin;
                            // loginfo.Revenue = Math.Round(loginfo.Income - spent, 2);
                            loginfo.Revenue = loginfo.Income - spent;
                            // make 

                            spent = 0.0;
                            cost = 0.0;


                            logger.SourceList.Add(loginfo);


                            totalRevenue = totalRevenue + loginfo.Revenue;
                            totalExpense = totalExpense + loginfo.TotalSpent;
                            totalIncome = totalIncome + loginfo.Income;
                            totalUnique = totalUnique + loginfo.Unique;
                            totalexp = totalexp + loginfo.Expiry;


                        }
                        if (logger.SourceList.Count > 0)
                        {
                            //logger.TotalRevenue = Math.Round(totalRevenue, 2);



                            logger.GrandSpent = Math.Round(totalExpense, 2);
                            logger.TotalIncome = totalIncome;
                            logger.TotalUnique = totalUnique;
                            logger.TotalExpiry = totalexp;

                            logger.TotalRevenue = Math.Round(logger.TotalIncome - logger.GrandSpent, 2, MidpointRounding.AwayFromZero);


                            loggerDetail.Add(logger);
                        }

                    }
                }
                return loggerDetail;
            }
            catch (Exception ex)
            {

                var m = ex.Message;
            }
            finally
            {
                loggerDetail.Clear();
            }
            return new List<LoggerDetails>();
        }

        public Task<List<LogCompany>> GetCompanyLogDetails(string day)
        {
            List<CompanyLog> loggerDetail = new List<CompanyLog>();

            if (day == "Current")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var globalid = _repo.GetMaxGlobalId(cdate).Result;
                var logResult = _repo.GetCompanyLoggerDetails(globalid).Result;
                //var srcResult = _repo.GetSourceDetails(globalid).Result;
                //foreach (var item in logResult)
                //{
                //    var sourlist = srcResult.Where(x => x.LoggerId == item.LoggerId).ToList();
                //    item.SourceList = sourlist;
                //}
                return Task.FromResult(logResult.ToList());


            }
            else if (day == "Previous")
            {



                var previousDate = DateTime.Now.AddDays(-1).ToShortDateString();
                var globalid = _repo.GetMaxGlobalId(previousDate).Result;
                var logResult = _repo.GetCompanyLoggerDetails(globalid).Result;
                //var srcResult = _repo.GetSourceDetails(globalid).Result;
                //foreach (var item in logResult)
                //{
                //    var sourlist = srcResult.Where(x => x.LoggerId == item.LoggerId).ToList();
                //    item.SourceList = sourlist;
                //}
                return Task.FromResult(logResult.ToList());

            }
            else
            {

                var searchdate = Convert.ToDateTime(day);
                var cdate = searchdate.Year + "-" + searchdate.Month + "-" + searchdate.Day;
                var globalid = _repo.GetMaxGlobalId(cdate).Result;
                var logResult = _repo.GetCompanyLoggerDetails(globalid).Result;
                //var srcResult = _repo.GetSourceDetails(globalid).Result;
                //foreach (var item in logResult)
                //{
                //    var sourlist = srcResult.Where(x => x.LoggerId == item.LoggerId).ToList();
                //    item.SourceList = sourlist;
                //}
                return Task.FromResult(logResult.ToList());
            }
        }

        public List<CpcReport> GetCPCReport(string day)
        {
            List<CpcReport> cpclist = new List<CpcReport>();

            if (day == "Current")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var currentdate = DateTime.Now.ToString();
                var previousDate = DateTime.Now.AddDays(-1);
                var year = previousDate.Year;
                var month = previousDate.Month;
                var day1 = previousDate.Day;
                var pdate = year + "-" + month + "-" + day1;


                var list = _repo.GetCpcReport(cdate, currentdate).Result;

                return list.ToList();


            }
            else if (day == "Previous")
            {



                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var currentdate = DateTime.Now.ToString();
                var previousDate = DateTime.Now.AddDays(-1);
                var year = previousDate.Year;
                var month = previousDate.Month;
                var day1 = previousDate.Day;
                var pdate = year + "-" + month + "-" + day1;
                var list = _repo.GetCpcReport(pdate, cdate).Result;
                return list.ToList();

            }
            else
            {

                //  var searchdate = Convert.ToDateTime(day);

                var searchdate = Convert.ToDateTime(day);

                var list = _repo.GetCpcReport(searchdate.ToShortDateString(), searchdate.AddDays(1).ToShortDateString()).Result;
                return list.ToList(); 
            }

        }


        public List<CpcReport> GetClickReport(string day)
        {
            List<CpcReport> cpclist = new List<CpcReport>();

            if (day == "Current")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var currentdate = DateTime.Now.ToString();
                var previousDate = DateTime.Now.AddDays(-1);
                var year = previousDate.Year;
                var month = previousDate.Month;
                var day1 = previousDate.Day;
                var pdate = year + "-" + month + "-" + day1;


                var list = _repo.GetCpcReport(cdate, currentdate).Result;

                return list.ToList();


            }
            else if (day == "Previous")
            {



                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var currentdate = DateTime.Now.ToString();
                var previousDate = DateTime.Now.AddDays(-1);
                var year = previousDate.Year;
                var month = previousDate.Month;
                var day1 = previousDate.Day;
                var pdate = year + "-" + month + "-" + day1;
                var list = _repo.GetCpcReport(pdate, cdate).Result;
                return list.ToList();

            }
            else
            {

                //  var searchdate = Convert.ToDateTime(day);

                var searchdate = Convert.ToDateTime(day);

                var list = _repo.GetCpcReport(searchdate.ToShortDateString(), searchdate.AddDays(1).ToShortDateString()).Result;
                return list.ToList();
            }

        }


        public Task<List<LoggerDetails>> GetJobLogDetails(string day)
        {
            List<LoggerDetails> loggerDetail = new List<LoggerDetails>();

            if (day != "1")
            {
               // var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                //var globalid= _repo.GetMaxGlobalId(cdate).Result;
                //var logResult = _repo.GetLoggerDetails(globalid).Result;

                List<LoggerDetails> loggers = new List<LoggerDetails>();


                var srcResult = _repo.GetSourceDetails(day).Result;
                foreach (var item in srcResult)
                {
                    //if (item.JobBoard == "INDEED JOBS")
                    //{
                    //    if (item.Source == "j2c")
                    //    {
                    //        if(item.clicktype==3)
                    //        item.clicktype = 1;
                    //        //item.Bot = 0;
                    //    }
                    //}
                
                }

                var dashboard = (from num in srcResult
                                 select num.JobBoard).Distinct();
                var slist = (from num in srcResult
                             select num.Source).Distinct();

                foreach (var item in dashboard)
                {
                    loggerDetail.Add(new LoggerDetails()
                    {
                        JobBoard = item
                    });
                }

                foreach (var item in srcResult)
                {
                    if (item.JobBoard == "INDEED JOBS")
                    {
                        if (item.Source == "j2c")
                        {
                            if (item.clicktype == 3)
                            {
                                item.clicktype = 1;
                                item.UC = item.Bot;
                            }
                        }
                    }

                }

                foreach (var item in loggerDetail)
                {
                    double totalspent = 0.0;
                    int TUnique=0;
                    int TExp = 0;
                    int TDup = 0;
                    int TBot = 0;
                    List<SourceDetails> sourceDetails = new List<SourceDetails>();
                    foreach (var sitem in slist)
                    {
                        var sd = new SourceDetails();
                        sd.Source = sitem;
                        int uc = 0;
                        int dc = 0;
                        int bc = 0;
                        var unique = srcResult.FirstOrDefault(x => x.clicktype == 1 && x.Source == sitem && x.JobBoard == item.JobBoard);
                        if (unique != null)
                        {
                            uc = unique.UC;
                            sd.Unique = uc;
                        }
                        var duplicate = srcResult.FirstOrDefault(x => x.clicktype == 2 && x.Source == sitem && x.JobBoard == item.JobBoard);
                        if (duplicate != null)
                        {
                            sd.Duplicate = duplicate.UC;
                        }
                        var botclicks = srcResult.FirstOrDefault(x => x.clicktype == 3 && x.Source == sitem && x.JobBoard == item.JobBoard);
                        if (botclicks != null)
                        {
                            sd.Bot = botclicks.UC;
                        }
                        var expclicks = srcResult.FirstOrDefault(x => x.clicktype == 9 && x.Source == sitem && x.JobBoard == item.JobBoard);

                        // var exp = 0;
                        if (expclicks != null)
                        {
                            sd.Expiry = expclicks.UC;
                        }
                        if (sd.Unique != 0 || sd.Bot != 0 || sd.Expiry != 0 && sd.Duplicate != 0)
                        {
                            if (sd.Source == "J2C"|| sd.Source == "j2c")
                            {
                                sd.ClickCost = 0.25;
                                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.25;
                            }
                            if (sd.Source == "J2C2")
                            {
                                sd.ClickCost = 0.22;
                                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.22;
                            }
                            if (sd.Source == "jcs")
                            {
                                sd.ClickCost = 0.20;
                                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.22;
                            }
                            if (sd.Source == "JLK")
                            {
                                sd.ClickCost = 0.25;
                                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.25;
                            }
                            if (sd.Source == "JBP")
                            {
                                sd.ClickCost = 0.23;
                                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.25;
                            }
                            if (sd.Source == "JRP")
                            {
                                sd.ClickCost = 0.25;
                                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.25;
                            }

                            totalspent = totalspent + sd.TotalSpent;
                            TUnique = TUnique + sd.Unique;
                            TBot=TBot+sd.Bot;
                            TExp = TExp + sd.Expiry;
                            TDup = TDup + sd.Duplicate;
                            
                            sourceDetails.Add(sd);
                        }
                          
                    }
                    item.TotalUnique = TUnique;
                    item.TotalDuplicate = TDup;
                    item.TotalExpiry = TExp;
                    item.TotalBot = TBot;
                    
                    item.GrandSpent =  Math.Round(totalspent, 2);
                    item.ActualRevenue = totalspent;
                    item.SourceList = sourceDetails;
                    item.TotalRevenue = Math.Round(item.TotalIncome - item.GrandSpent, 2, MidpointRounding.AwayFromZero);


                    

                }


                return Task.FromResult(loggerDetail.ToList());
            }





            //foreach (var item in logResult)
            //{
            //    var sourlist = srcResult.Where(x => x.LoggerId == item.LoggerId).ToList();
            //    item.SourceList = sourlist;
            //}
            
        

            
            //else if (day == "Previous")
            //{



            //    List<LoggerDetails> loggers = new List<LoggerDetails>();


            //    var srcResult = _repo.GetSourceDetails(day).Result;
            //    var dashboard = (from num in srcResult
            //                     select num.JobBoard).Distinct();
            //    var slist = (from num in srcResult
            //                 select num.Source).Distinct();

            //    foreach (var item in dashboard)
            //    {
            //        loggerDetail.Add(new LoggerDetails()
            //        {
            //            JobBoard = item
            //        });
            //    }
            //    foreach (var item in loggerDetail)
            //    {
            //        List<SourceDetails> sourceDetails = new List<SourceDetails>();
            //        double totalspent = 0.0;
            //        int TUnique = 0;
            //        int TExp = 0;
            //        int TDup = 0;
            //        int TBot = 0;
            //        foreach (var sitem in slist)
            //        {
            //            var sd = new SourceDetails();
            //            sd.Source = sitem;
            //            int uc = 0;
            //            int dc = 0;
            //            int bc = 0;
            //            var unique = srcResult.FirstOrDefault(x => x.clicktype == 1 && x.Source == sitem && x.JobBoard == item.JobBoard);
            //            if (unique != null)
            //            {
            //                uc = unique.UC;
            //                sd.Unique = uc;
            //            }
            //            var duplicate = srcResult.FirstOrDefault(x => x.clicktype == 2 && x.Source == sitem && x.JobBoard == item.JobBoard);
            //            if (duplicate != null)
            //            {
            //                sd.Duplicate = duplicate.UC;
            //            }
            //            var botclicks = srcResult.FirstOrDefault(x => x.clicktype == 3 && x.Source == sitem && x.JobBoard == item.JobBoard);
            //            if (botclicks != null)
            //            {
            //                sd.Bot = botclicks.UC;
            //            }
            //            var expclicks = srcResult.FirstOrDefault(x => x.clicktype == 9 && x.Source == sitem && x.JobBoard == item.JobBoard);

            //            // var exp = 0;
            //            if (expclicks != null)
            //            {
            //                sd.Expiry = expclicks.UC;
            //            }



            //            if (sd.Source == "J2C" || sd.Source == "j2c")
            //            {
            //                sd.ClickCost = 0.25;
            //                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.25;
            //            }
            //            if (sd.Source == "J2C2")
            //            {
            //                sd.ClickCost = 0.22;
            //                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.22;
            //            }
            //            if (sd.Source == "jcs")
            //            {
            //                sd.ClickCost = 0.20;
            //                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.22;
            //            }
            //            if (sd.Source == "JLK")
            //            {
            //                sd.ClickCost = 0.25;
            //                sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.25;
            //            }

            //            totalspent = totalspent + sd.TotalSpent;
            //            TUnique = TUnique + sd.Unique;
            //            TBot = TBot + sd.Bot;
            //            TExp = TExp + sd.Expiry;
            //            TDup = TDup + sd.Duplicate;

            //            sourceDetails.Add(sd);
            //        }

                
            //    item.TotalUnique = TUnique;
            //    item.TotalDuplicate = TDup;
            //    item.TotalExpiry = TExp;
            //    item.TotalBot = TBot;

            //    item.GrandSpent = Math.Round(totalspent, 2);
            //    item.ActualRevenue = totalspent;
            //    item.SourceList = sourceDetails;
            //    item.TotalRevenue = Math.Round(item.TotalIncome - item.GrandSpent, 2, MidpointRounding.AwayFromZero);


            //}
            //return Task.FromResult(loggerDetail.ToList());

            //}
            //else
            //{

            //    List<LoggerDetails> loggers = new List<LoggerDetails>();


            //    var srcResult = _repo.GetSourceDetails(day).Result;
            //    var dashboard = (from num in srcResult
            //                     select num.JobBoard).Distinct();
            //    var slist = (from num in srcResult
            //                 select num.Source).Distinct();

            //    foreach (var item in dashboard)
            //    {
            //        loggerDetail.Add(new LoggerDetails()
            //        {
            //            JobBoard = item
            //        });
            //    }
            //    foreach (var item in loggerDetail)
            //    {
            //        List<SourceDetails> sourceDetails = new List<SourceDetails>();
            //        var totalspent = 0.0;
            //        foreach (var sitem in slist)
            //        {
            //            var sd = new SourceDetails();
            //            sd.Source = sitem;
            //            int uc = 0;
            //            int dc = 0;
            //            int bc = 0;
            //            var unique = srcResult.FirstOrDefault(x => x.clicktype == 1 && x.Source == sitem && x.JobBoard == item.JobBoard);
            //            if (unique != null)
            //            {
            //                uc = unique.UC;
            //                sd.Unique = uc;
            //            }
            //            var duplicate = srcResult.FirstOrDefault(x => x.clicktype == 2 && x.Source == sitem && x.JobBoard == item.JobBoard);
            //            if (duplicate != null)
            //            {
            //                sd.Duplicate = duplicate.UC;
            //            }
            //            var botclicks = srcResult.FirstOrDefault(x => x.clicktype == 3 && x.Source == sitem && x.JobBoard == item.JobBoard);
            //            if (botclicks != null)
            //            {
            //                sd.Bot = botclicks.UC;
            //            }
            //            var expclicks = srcResult.FirstOrDefault(x => x.clicktype == 9 && x.Source == sitem && x.JobBoard == item.JobBoard);

            //            // var exp = 0;
            //            if (sd.Unique != 0 || sd.Bot != 0 || sd.Expiry != 0 && sd.Duplicate != 0)
            //            {
            //                if (sd.Source == "J2C")
            //                {
            //                    sd.ClickCost = 0.25;
            //                    sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.25;
            //                }
            //                if (sd.Source == "J2C2")
            //                {
            //                    sd.ClickCost = 0.22;
            //                    sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.22;
            //                }
            //                if (sd.Source == "jcs")
            //                {
            //                    sd.ClickCost = 0.20;
            //                    sd.TotalSpent = (sd.Unique + sd.Expiry) * 0.22;
            //                }
            //                totalspent = totalspent + sd.TotalSpent;
            //                sourceDetails.Add(sd);
            //            }

            //        }
            //        // item.PayCost = 100;
            //        item.GrandSpent = Math.Round(totalspent, 2);
            //        item.ActualRevenue = totalspent;
            //        item.SourceList = sourceDetails;
            //        item.TotalUnique = 288;
            //        item.TotalRevenue = Math.Round(item.TotalIncome - item.GrandSpent, 2, MidpointRounding.AwayFromZero);

            //        item.SourceList = sourceDetails;
            //    }
                return Task.FromResult(loggerDetail.ToList());
            }      
        


        public List<JobsClickModel> GetJobsClicksInformation1()
        {
            var clicksList = new List<JobsClickModel>();
            var currentLiveAlerts = _repo.GetCurrentClicks().Result;
            var previousDayAlerts = _repo.GetPreviousDayClicks().Result;
            var ExpiryClicks = _repo.GetCurrentExpiryClicks().Result;
            foreach (var item in currentLiveAlerts)
            {
                clicksList.Add(new JobsClickModel() { Source = item.Source, NoOfClicks = item.NoOfClicks });
            }
            foreach (var item in previousDayAlerts)
            {
                if (!clicksList.Any(x => x.Source == item.Source))
                {
                    clicksList.Add(new JobsClickModel() { Source = item.Source, PredayClicks = item.NoOfClicks });
                }
            }

            foreach (var pitem in previousDayAlerts)
            {
                foreach (var item in clicksList)
                {
                    if (pitem.Source == item.Source)
                    {
                        item.PredayClicks = pitem.NoOfClicks;
                    }
                }

            }

            foreach (var eitem in ExpiryClicks)
            {
                foreach (var item in clicksList)
                {
                    if (eitem.Source == item.Source)
                    {
                        item.ExpClicks = eitem.NoOfClicks;
                    }
                }

            }

            return clicksList;
        }

        public List<ItjobCafeApi.Models.JobMaster> GetCurrentJobs(int source,string sort="",string key="")
        {
            var jobs = _repo.GetCurrentJobs(source,sort,key).Result.ToList<JobMaster>();
            var directs = _repo.GetDirectJobs().Result;
            foreach (var item in jobs)
            {
                if (directs.Any(x => x == item.ID))
                {
                    item.TitleMatch = 1;
                }
            }
            return jobs;

        }

        public List<ItjobCafeApi.Models.JobMaster> GetCurrentAppcastJobs(int source, string sort = "", string key = "",string state="")
        {
            var jobs = _repo.GetCurrentAppcastJobs(source, sort, key,state).Result.ToList<JobMaster>();
            var directs = _repo.GetDirectJobs().Result;
            foreach (var item in jobs)
            {
                if (directs.Any(x => x == item.ID))
                {
                    item.TitleMatch = 1;
                }
            }
            return jobs;

        }


        public JobMaster GetJobDetail(int id, string jobId)
        {
            return _repo.GetJobDetails(id, jobId).Result;

        }

        public List<JobMaster> GetJobsForSoftpro(int source)
        {
            var jobs = _repo.GetCurrentJobs(source).Result.ToList<JobMaster>();
            var directs = _repo.GetDirectJobs().Result;
            foreach (var item in jobs)
            {
                if (directs.Any(x => x == item.ID))
                {
                    item.TitleMatch = 1;
                }
            }
            return jobs;
        }


        public bool InsertRevenueSource(List<TempSourceCharges> sources)
        {
            return _repo.InsertRevenueSources(sources).Result;
        }


        public bool AddDicePost(DiceTrackerModel model)
        {
            return _repo.InsertDiceJobPost(model);
        }

        public bool EditDicePost(DiceTrackerModel model)
        {
            return _repo.UpdateDiceTracker(model);
        }

        public List<DiceTrackerModel> GetDiceJobPosts()
        {
            return _repo.GetDiceTracks();
        }

        public DiceTrackerModel GetDiceJobPost(int sno)
        {
            return new DiceTrackerModel();
        }


        public List<RangeModel> GetRangeDetail(int source)
        {

            return _repo.GetPriceRanges(source).Result.ToList();

        }


        public List<LogDetail> GetLogAnalysis(string day)
        {

            return _repo.GetLogAnalsys(day).Result.ToList();

        }

        public Task<IEnumerable<CpcReport>> GetClickReport(string fromdate, string todate)
        {
            throw new NotImplementedException();
        }
    }
  

}