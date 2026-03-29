using ItjobCafeApi.FeedsData.Infrastracture;
using System;
using System.Collections.Generic;
using Dapper;
using System.Threading.Tasks;
using System.Data;
using ItjobCafeApi.FeedsData.Entities;
using ItjobCafeApi.Models;
using System.Linq;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public class DashBoardRepository:IDashBoardRepository
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IJobs4allConnectionFactory _jobs4allConnectionFactory;

        public DashBoardRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IJobs4allConnectionFactory jobconnectionfactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _jobs4allConnectionFactory = jobconnectionfactory;
        }
        
        
        
        
        #region Live Jobs
        public Task<IEnumerable<JobsModel>> GetLiveJobs()
        {
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobsModel>(_connectionFactory.GetConnection, "JOBS_STATISTICS", param, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<JobsModel>>(list);
        }
        public Task<IEnumerable<LogDetail>> GetLogDetails(string day)
        {
            var queryParameters = new DynamicParameters();
            if (day == "Current")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var nextday = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + (DateTime.Now.Day);
                queryParameters.Add("@fromdate", cdate);
                queryParameters.Add("@todate", DateTime.Now.AddDays(1).ToShortDateString());
            }
            else if (day == "Previous")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var previousDate = DateTime.Now.AddDays(-1).ToShortDateString();
                queryParameters.Add("@fromdate", previousDate);
                queryParameters.Add("@todate", cdate);

            }
            else
            {
                var searchdate = Convert.ToDateTime(day);

                var cdate = searchdate.Year + "-" + searchdate.Month + "-" + searchdate.Day;
                var nextday = searchdate.Year + "-" + searchdate.Month + "-" + (searchdate.Day);
                queryParameters.Add("@fromdate", searchdate.ToShortDateString());
                queryParameters.Add("@todate",searchdate.AddDays(1).ToShortDateString());

            }
           
            var list = SqlMapper.Query<LogDetail>(_connectionFactory.GetConnection, "Get_loginfo_sp", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<LogDetail>>(list);


        }


        public Task<IEnumerable<LogDetail>> GetLogAnalsys(string day)
        {
            var queryParameters = new DynamicParameters();
            if (day == "Current")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var nextday = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + (DateTime.Now.Day);
                queryParameters.Add("@fromdate", cdate);
                queryParameters.Add("@todate", DateTime.Now.AddDays(1).ToShortDateString());
            }
            else if (day == "Previous")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var previousDate = DateTime.Now.AddDays(-1).ToShortDateString();
                queryParameters.Add("@fromdate", previousDate);
                queryParameters.Add("@todate", cdate);

            }
            else
            {
                var searchdate = Convert.ToDateTime(day);

                var cdate = searchdate.Year + "-" + searchdate.Month + "-" + searchdate.Day;
                var nextday = searchdate.Year + "-" + searchdate.Month + "-" + (searchdate.Day);
                queryParameters.Add("@fromdate", searchdate.ToShortDateString());
                queryParameters.Add("@todate", searchdate.AddDays(1).ToShortDateString());

            }

            var list = SqlMapper.Query<LogDetail>(_connectionFactory.GetConnection, "Get_loginfo_sp1", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<LogDetail>>(list);


        }



        public Task<int> GetMaxGlobalId(string day)
        {

           var sql= " select Max(Globalid) from[ITJClogs].[dbo].[DashboardService] where JobRun=2 and TransactionDate = '" + day+"'";
           var list = SqlMapper.ExecuteScalar<int>(_logConnectionFactory.GetConnection, sql, commandType: CommandType.Text);
           return Task.FromResult<int>(list);
        }

        public Task<IEnumerable<LoggerDetails>> GetLoggerDetails(int globalid)
        {
            var queryParameters = new DynamicParameters();

            var sql = "select * from LoggerDetails where globalid =" + globalid;
            var list = SqlMapper.Query<LoggerDetails>(_logConnectionFactory.GetConnection, sql, queryParameters, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<LoggerDetails>>(list);
        }

        public Task<IEnumerable<LogCompany>> GetCompanyLoggerDetails(int globalid)
        {
            var queryParameters = new DynamicParameters();

            var sql = "select * from LogCompanyDetails  where globalid =" + globalid + "  order by count desc, company, jobboard";
            var list = SqlMapper.Query<LogCompany>(_logConnectionFactory.GetConnection, sql, queryParameters, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<LogCompany>>(list);
        }

        public Task<IEnumerable<SourceDetails>> GetSourceDetails(string day)
        {
            
            


            var queryParameters = new DynamicParameters();
            if (day == "Current")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var ndate = DateTime.Now.AddDays(+1);
                var nextday = ndate.Year + "-" + ndate.Month + "-" + (ndate.Day);
                queryParameters.Add("@fromdate", cdate);
                queryParameters.Add("@todate", ndate);
            }
            else if (day == "Previous")
            {
                var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                var pDate = DateTime.Now.AddDays(-1);

                var previousDate = pDate.Year+"-"+ pDate.Month + "-" + pDate.Day;
                queryParameters.Add("@fromdate", previousDate);
                queryParameters.Add("@todate", cdate);

            }
            else
            {
                 var searchdate = Convert.ToDateTime(day);

                 var cdate = searchdate.Year + "-" + searchdate.Month + "-" + searchdate.Day;
                var nday = searchdate.AddDays(1);
                var nextday = nday.Year + "-" + nday.Month + "-" + (nday.Day);
              


                queryParameters.Add("@fromdate", cdate);
                queryParameters.Add("@todate", nextday);

            }

            var list = SqlMapper.Query<SourceDetails>(_logConnectionFactory.GetConnection, "DailyReport_dashboad", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<SourceDetails>>(list);
        }



        public Task<IEnumerable<TrafficModel>> GetTrafficCharges(string day="")
        {

          
            var list = SqlMapper.Query<TrafficModel>(_logConnectionFactory.GetConnection, "SELECT ShortName ,cost from Tbl_TrafficCharges");
            string currentdate = "";
            var queryParameters = new DynamicParameters();
            if (day == "Current")
            {
                // var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                currentdate = Convert.ToDateTime(DateTime.Now).ToShortDateString();
            }
            else if (day == "Previous")
            {
                // var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                currentdate = DateTime.Now.AddDays(-1).ToShortDateString();


            }
            else
            {
                currentdate = Convert.ToDateTime(day).ToShortDateString();
            }

            var explist = SqlMapper.Query<TrafficModel>(_logConnectionFactory.GetConnection, "SELECT  [SOURCE] ,[ActualExpense] as Expense  FROM [ExpenseSources] where transactionDate='" + currentdate + "'");

            foreach (var item1 in list)
            {
                var expitem=explist.FirstOrDefault(x => x.Source == item1.ShortName);
                if (expitem != null)
                {
                    item1.Expense = expitem.Expense;
                }
                else
                {
                    item1.Expense = 0.0;
                }
            }

            return Task.FromResult<IEnumerable<TrafficModel>>(list);

        }

        public Task<IEnumerable<RevenueSource>> GetSourceMargins(string day)
        {
            var currentdate = "";
            if (string.IsNullOrEmpty(day))
            {
                currentdate = Convert.ToDateTime(DateTime.Now).ToShortDateString();
            }
           
            var queryParameters = new DynamicParameters();
            if (day == "Current")
            {
                // var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                currentdate = Convert.ToDateTime(DateTime.Now).ToShortDateString();
            }

            else if (day == "Previous")
            {
                // var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                currentdate = DateTime.Now.AddDays(-1).ToShortDateString();


            }
            else
            {
                currentdate = Convert.ToDateTime(day).ToShortDateString();
            }

            var list = SqlMapper.Query<RevenueSource>(_logConnectionFactory.GetConnection, "select sm.Sourceid,sm.source, RS.clickcost,RS.actualmargin from SourceMaster SM left join RevenueSources RS on SM.SourceId=RS.SourceId and  Rs.transactionDate='" + currentdate+"'");
            return Task.FromResult<IEnumerable<RevenueSource>>(list);


        }

       



        public Task<bool> InsertRevenueSources(List<TempSourceCharges> Sources1)


        {

            var transactionDate = Sources1.Select(x => x.TransactionDate).FirstOrDefault();

            var MM = Sources1.Where(x => (!x.Source.Contains("s-") && x.Source.Length < 3));
            var ss = Sources1.Where(x => x.Source.Contains("s-"));
            var yy = Sources1.Where(x => x.Source.Length > 5);



            System.Text.StringBuilder sb = new System.Text.StringBuilder();
           

            foreach (var item in MM)
            {
                var sourceId = Convert.ToInt16(item.Source);
                var actualMargin = 0.0;
                var actualValue = ss.FirstOrDefault(x => x.Source == "s-" + sourceId);
                if (actualValue != null)
                {
                    actualMargin = actualValue.Value;
                }
                //var queryParameters = new DynamicParameters();
                //queryParameters.Add("@TransactionDate", item.TransactionDate.ToShortDateString());
                //queryParameters.Add("@SourceId", sourceId);
                //queryParameters.Add("@clickCost", item.Value);
                //queryParameters.Add("@actualMargin", actualMargin);
                //var success = SqlMapper.Execute(_logConnectionFactory.GetConnection, "REVENUSOURCEUPDATE", queryParameters, commandType: CommandType.StoredProcedure);
                var text =
                "INSERT INTO [dbo].[RevenueSources]([TransactionDate]  ,[SOURCEID],[ClickCost],[ActualMargin]) values('"+transactionDate.ToShortDateString()+"',"+sourceId +","+item.Value +","+ actualMargin+");";
                sb.Append(text);

            }


            if (transactionDate != null)
            {
                var sqlmain = "Delete from [dbo].[RevenueSources] where TransactionDate='" + transactionDate.ToShortDateString() + "';";
                sqlmain = sqlmain + sb.ToString();

                if (transactionDate < DateTime.Now)
                {
                    var sql1 = "";
                   sql1=  "INSERT INTO[dbo].[DashboardService] ([TransactionDate],[LastUpdate],[JobRun]) ";
                   sql1 = sql1 + "VALUES ('" + transactionDate + "','" + DateTime.Now + "'," + 1 + ");";
                    sqlmain = sqlmain + sql1;
                }

                SqlMapper.Execute(_logConnectionFactory.GetConnection, sqlmain);
            }



            // var sql = "INSERT INTO [dbo].[DashboardService] ([TransactionDate],[LastUpdate],[JobRun]) ";
            //sql = sql + "VALUES ('" + transactionDate.ToShortDateString() + "','" + DateTime.Now + "'," + 1 + ")";


            //foreach (var item in yy)
            //{

            //    var queryParameters = new DynamicParameters();
            //    queryParameters.Add("@TransactionDate", item.TransactionDate.ToShortDateString());
            //    queryParameters.Add("@Source", item.Source.Substring(4));
            //    queryParameters.Add("@cost", item.Value);
            //    var success = SqlMapper.Execute(_logConnectionFactory.GetConnection, "TRAFICSOURCEUPDATE", queryParameters, commandType: CommandType.StoredProcedure);

            //}
            //if (transactionDate != null)
            //    SqlMapper.Execute(_logConnectionFactory.GetConnection, sql);

            return Task.FromResult<bool>(true);

        }



        public Task<IEnumerable<string>> GetBlockIps()            
        {
            var query = "SELECT ip FROM Tbl_jobviewLog where ViewedDate > getdate()-15 GROUP BY ip HAVING COUNT(ip) > 30 order by count(ip)";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<string>(_logConnectionFactory.GetConnection, query, param, commandType: CommandType.Text);


            return Task.FromResult<IEnumerable<string>>(list);
        }
      
   
        public Task<IEnumerable<JobsModel>> GetCurrentDayJobs()
        {
            var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
            var query = "select sourceid, count(*) as NoOfJobs from tbl_JobMaster where posted_at > '"+cdate + "'  group by sourceid ";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobsModel>(_connectionFactory.GetConnection, query, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<JobsModel>>(list);
        }

        public Task<IEnumerable<JobsModel>> GetPreviousDayJobs()
        {

            var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
            var previousDate = DateTime.Now.AddDays(-1);
            var year = previousDate.Year;
            var month = previousDate.Month;
            var day = previousDate.Day;
            var pdate = year + "-" + month + "-" + day;
            var query = "select sourceid, count(*) as NoOfJobs from tbl_JobMaster where posted_at > '"+pdate+"' and posted_at< '"+ cdate +"' group by sourceid";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobsModel>(_connectionFactory.GetConnection, query, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<JobsModel>>(list);

        }
        #endregion 

        public Task<IEnumerable<JobLog>> GetCurrentClicks()
        {
            var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
            var query = "SELECT     [Source],count(Source) as 'NoOfClicks' ";    
            query=query + "  FROM [Tbl_jobviewLog] where vieweddate>'"+ cdate +"' group by source ";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobLog>(_logConnectionFactory.GetConnection, query, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<JobLog>>(list);
        }

        public Task<IEnumerable<JobLog>> GetCurrentExpiryClicks()
        {
            var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
            var query = "SELECT     [Source],count(Source) as 'NoOfClicks' ";
            query = query + "  FROM [Tbl_jobviewLog] where vieweddate>'" + cdate + "' and Notes like '%EXP%' group by source ";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobLog>(_logConnectionFactory.GetConnection, query, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<JobLog>>(list);
        }

        public Task<IEnumerable<JobLog>> GetPreviousDayClicks()
        {

            var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
            var previousDate = DateTime.Now.AddDays(-1);
            var year = previousDate.Year;
            var month = previousDate.Month;
            var day = previousDate.Day;
            var pdate = year + "-" + month + "-" + day;
            var query = "SELECT     [Source],count(Source) as 'NoOfClicks' ";
            query = query + "  FROM [Tbl_jobviewLog] where vieweddate>'" + pdate + "' and  vieweddate < '" + cdate + "' group by source ";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobLog>(_logConnectionFactory.GetConnection, query, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<JobLog>>(list);

        }

        public Task<IEnumerable<JobMaster>> GetCurrentAppcastJobs(int source, string sort = "", string key = "",string state="")
        {
            var sql = "";

            if (key == "undefined")
                key = "";
            if (sort == "undefined")
                sort = "0";
            if (state == "undefined")
                state = "All";
            //    var success = SqlMapper.Execute(_logConnectionFactory.GetConnection, "TRAFICSOURCEUPDATE", queryParameters, commandType: CommandType.StoredProcedure);

            if (key == "")
            {
                key = "Z";
            }
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@state", state);
              queryParameters.Add("@key", key);
               queryParameters.Add("@sort", sort);
            queryParameters.Add("@category", "");
            queryParameters.Add("@source", source);
            

            var list = SqlMapper.Query<JobMaster>(_connectionFactory.GetConnection,"GetAppcastJobs",queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<JobMaster>>(list);
        }

        public Task<IEnumerable<DailyReportModel>> DailyReport(string month, string Source)
        {
            var param = new DynamicParameters();
            var sql = "SELECT  [TransDate],[Source],[Feed],[Clicks],[Exp],[Duplicate],[Bot]  FROM [ITJClogs].[dbo].[DailyReport] where MONTH(Transdate)="+month+" and source='"+Source+"'";
            var list = SqlMapper.Query<DailyReportModel>(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<DailyReportModel>>(list);
          
        }

        


        public Task<IEnumerable<JobMaster>> GetCurrentJobs(int source,string sort="",string key="")
        {
            var sql="";
            if (key == "undefined")
                key = string.Empty;

            if (source == 60)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by m.state";
                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.company like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by m.state";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobwallet] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=60  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED DESC";
                    }

                }
            }
        



            if (source == 1)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.ITJCFLAG=1 AND   JM.Title like '%" + key + "%' order by T.CPA DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.ITJCFLAG=1   order by T.CPA DESC";
                    }

                }



                else if (sort == "3")
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1  and    JM.Title like '%" + key + "%' order by JM.State";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1 AND   order by JM.State";
                    }
                }

                else if (sort == "4")
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1   and JM.ITJCFLAG=1   and JM.company like '%" + key + "%' order by t.cpa desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1  AND   JM.ITJCFLAG=1 order by jm.company desc";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key) )
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1 AND  JM.ITJCFLAG=1  and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, t.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA  ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1   and JM.ITJCFLAG=1   order by JM.PUBLISHED DESC";

                    }

                }
            }



            if (source == 24)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1 AND T.appcast_category='Technology' AND JM.Posted_at > getdate()-30 and JM.Title like '%" + key + "%' order by T.CPA DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1 AND T.appcast_category='Technology' AND JM.Posted_at > getdate()-30  order by T.CPA DESC";
                    }

                }



                else if (sort == "3")
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1 AND T.appcast_category='Technology' AND JM.Posted_at > getdate()-30 and JM.Title like '%" + key + "%' order by JM.State";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1 AND T.appcast_category='Technology' AND JM.Posted_at > getdate()-30  order by JM.State";
                    }
                }

                else if (sort == "4")
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1 AND  JM.Posted_at > getdate()-30 and JM.company like '%" + key + "%' order by t.cpa desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1  AND JM.Posted_at > getdate()-30  order by t.cpa desc";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM [dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1  AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA  ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [tbl_joveojobsCPA] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=24  AND JM.ID=JS.ID and JS.StatusID= 1  AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED DESC";

                    }

                }
            }




            if (source == 31)
                {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by m.state";
                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.company like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by m.state";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_linkupjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=31  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED DESC";
                    }

                }

                    //  sql = sql + " SELECT TOP 1000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference AND T.STATUS='Active' and JM.Posted_at > getdate()-10  ORDER BY  T.CPA DESC,JM.PUBLISHED desc";     

                    // sql = sql + "SELECT TOP 3000 ID, Title, Company, City, State,  CONVERT(varchar, POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, PUBLISHED, 23) as PublishedDate, Zip,  SOURCEID, '' as cpa ,'' as cpc FROM[Feeds].[dbo].[tbl_JobMaster]   WHERE  job_reference IN(SELECT job_reference FROM [Feeds].[dbo].[temp_tbl_ClickTraderjobs] where category like '%Software/IT%' OR category LIKE '%IT and Computers%'  OR CATEGORY = 'IT' OR CATEGORY = 'IT / Computing / Software' AND company NOT LIKE '%Intuit%')";



              }


            if (source == 50)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1 order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1 and JM.State like '%" + key + "%' order by jm.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1  order by jm.state";
                    }
                }
                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.company like '%" + key + "%' order by jm.company";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1  order by jm.company";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_IndeedJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=50  AND JM.ID=JS.ID and JS.StatusID= 1  order by JM.PUBLISHED DESC";
                    }

                }

                //  sql = sql + " SELECT TOP 1000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference AND T.STATUS='Active' and JM.Posted_at > getdate()-10  ORDER BY  T.CPA DESC,JM.PUBLISHED desc";     

                // sql = sql + "SELECT TOP 3000 ID, Title, Company, City, State,  CONVERT(varchar, POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, PUBLISHED, 23) as PublishedDate, Zip,  SOURCEID, '' as cpa ,'' as cpc FROM[Feeds].[dbo].[tbl_JobMaster]   WHERE  job_reference IN(SELECT job_reference FROM [Feeds].[dbo].[temp_tbl_ClickTraderjobs] where category like '%Software/IT%' OR category LIKE '%IT and Computers%'  OR CATEGORY = 'IT' OR CATEGORY = 'IT / Computing / Software' AND company NOT LIKE '%Intuit%')";



            }

            if (source == 8)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1 order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1 and JM.State like '%" + key + "%' order by jm.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1  order by jm.state";
                    }
                }
                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.company like '%" + key + "%' order by jm.company";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1  order by jm.company";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Jobtargetjobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=8  AND JM.ID=JS.ID and JS.StatusID= 1  order by JM.PUBLISHED DESC";
                    }

                }

                //  sql = sql + " SELECT TOP 1000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference AND T.STATUS='Active' and JM.Posted_at > getdate()-10  ORDER BY  T.CPA DESC,JM.PUBLISHED desc";     

                // sql = sql + "SELECT TOP 3000 ID, Title, Company, City, State,  CONVERT(varchar, POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, PUBLISHED, 23) as PublishedDate, Zip,  SOURCEID, '' as cpa ,'' as cpc FROM[Feeds].[dbo].[tbl_JobMaster]   WHERE  job_reference IN(SELECT job_reference FROM [Feeds].[dbo].[temp_tbl_ClickTraderjobs] where category like '%Software/IT%' OR category LIKE '%IT and Computers%'  OR CATEGORY = 'IT' OR CATEGORY = 'IT / Computing / Software' AND company NOT LIKE '%Intuit%')";



            }



            if (source ==2)
            {
                if (sort == "2")
                {


                    sql = sql + "SELECT TOP 3000 tz.ID      ,tz.JobTitle as Title      ,tz.City      ,tz.State      ,tz.Zip      ,tz.job_type      , CONVERT(varchar, tz.posted_at, 23)  AS POSTEDDATE ,tz.job_reference";
                    sql = sql + "   ,tz.company      ,tz.url      ,tz.InsertedDate as PublishedDate      ,tz.StatusID      ,tz.CloseDate      ,cpc.cpc as cpa";
                    sql = sql + "  ,[Technology]   FROM [Feeds].[dbo].[tbl_zipJobs] tz inner join tbl_jobcpc cpc on cpc.id=tz.id where statusid=1  order by cpc.cpc desc";
                }
                else
                {
                    sql = sql + "SELECT TOP 3000 tz.ID      ,tz.JobTitle as Title      ,tz.City      ,tz.State      ,tz.Zip      ,tz.job_type      , CONVERT(varchar, tz.posted_at, 23)  AS POSTEDDATE ,tz.job_reference";
                    sql = sql + "   ,tz.company      ,tz.url      ,tz.InsertedDate as PublishedDate      ,tz.StatusID      ,tz.CloseDate      ,cpc.cpc as cpa";
                    sql = sql + "  ,[Technology]   FROM [Feeds].[dbo].[tbl_zipJobs] tz inner join tbl_jobcpc cpc on cpc.id=tz.id where statusid=1  order by inserteddate desc";

                }

            }

            if (source == 51)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by jm.state";
                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.company like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by jm.company";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Radancy] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=51  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED DESC";
                    }

                }

            }

                if (source ==10)
                {
                    if (sort == "2")
                    {

                        if (!string.IsNullOrEmpty(key))
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by T.CPc desc";

                        }
                        else
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by T.CPc desc";
                        }

                    }
                    else if (sort == "3")
                    {

                        if (!string.IsNullOrEmpty(key))
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by m.state";

                        }
                        else
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by jm.state";
                        }
                    }

                    else if (sort == "4")
                    {

                        if (!string.IsNullOrEmpty(key))
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.company like '%" + key + "%'";

                        }
                        else
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by jm.company";
                        }
                    }

                    else
                    {
                        if (!string.IsNullOrEmpty(key))
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                        }
                        else
                        {
                            sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_Pandalogic] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=19  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED DESC";
                        }

                    }



                    //  sql = sql + " SELECT TOP 1000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference AND T.STATUS='Active' and JM.Posted_at > getdate()-10  ORDER BY  T.CPA DESC,JM.PUBLISHED desc";     

                    // sql = sql + "SELECT TOP 3000 ID, Title, Company, City, State,  CONVERT(varchar, POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, PUBLISHED, 23) as PublishedDate, Zip,  SOURCEID, '' as cpa ,'' as cpc FROM[Feeds].[dbo].[tbl_JobMaster]   WHERE  job_reference IN(SELECT job_reference FROM [Feeds].[dbo].[temp_tbl_ClickTraderjobs] where category like '%Software/IT%' OR category LIKE '%IT and Computers%'  OR CATEGORY = 'IT' OR CATEGORY = 'IT / Computing / Software' AND company NOT LIKE '%Intuit%')";



                
            }






            if (source ==101)
            {
                sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [temp_tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1  AND JM.Posted_at > getdate()-10  order BY T.CPA DESC";
                //  sql = sql + " SELECT TOP 1000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference AND T.STATUS='Active' and JM.Posted_at > getdate()-10  ORDER BY  T.CPA DESC,JM.PUBLISHED desc";     

                // sql = sql + "SELECT TOP 3000 ID, Title, Company, City, State,  CONVERT(varchar, POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, PUBLISHED, 23) as PublishedDate, Zip,  SOURCEID, '' as cpa ,'' as cpc FROM[Feeds].[dbo].[tbl_JobMaster]   WHERE  job_reference IN(SELECT job_reference FROM [Feeds].[dbo].[temp_tbl_ClickTraderjobs] where category like '%Software/IT%' OR category LIKE '%IT and Computers%'  OR CATEGORY = 'IT' OR CATEGORY = 'IT / Computing / Software' AND company NOT LIKE '%Intuit%')";



            }

            if (source == 26)
            {
                // sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [temp_tbl_appcastjobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=1  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED , t.cpa desc";
                //  sql = sql + " SELECT TOP 1000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference AND T.STATUS='Active' and JM.Posted_at > getdate()-10  ORDER BY  T.CPA DESC,JM.PUBLISHED desc";     

                sql = sql + "SELECT TOP 3000 ID, Title, Company, City, State,  CONVERT(varchar, POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, PUBLISHED, 23) as PublishedDate, Zip,  SOURCEID, '' as cpa ,'' as cpc FROM[Feeds].[dbo].[tbl_JobMaster]   WHERE  job_reference IN(SELECT job_reference FROM [Feeds].[dbo].[temp_tbl_ClickTraderjobs] where category like '%Software/IT%' OR category LIKE '%IT and Computers%'  OR CATEGORY = 'IT' OR CATEGORY = 'IT / Computing / Software' AND company NOT LIKE '%Intuit%')";



            }

            if (source == 30)
            {

                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by jm.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by jm.state";
                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.company like '%" + key + "%' order by jm.company";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by jm.company";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_APPCASTCPCJOBS] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=30  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED DESC";
                    }

                }


            }

            //if (source == 9)
            //{
            //    sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, '' as cpca,t.cpc FROM[dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED desc";
            //}



            if (source == 9)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by m.state";
                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.company like '%" + key + "%' order by m.company";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by m.company";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10 and JM.Title like '%" + key + "%' order by JM.PUBLISHED DESC";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_RealMatchJobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=9  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED DESC";
                    }

                }

            }





            if (source == 55)
            {
                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.Title like '%" + key + "%' order by T.CPc desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1  order by T.CPc desc";
                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1 AND  JM.Title like '%" + key + "%' order by m.state";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1  order by m.state";
                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1 AND  JM.company like '%" + key + "%' order by m.company";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1  order by m.company";
                    }
                }

                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1  and JM.Title like '%" + key + "%' order by M.PUBLISHED desc";

                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID,t.cpc as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_zippiajobs] T, [TBl_Job_Status] JS WHERE JM.ID=T.ID and jm.sourceid=55  AND JM.ID=JS.ID and JS.StatusID= 1   order by JM.PUBLISHED DESC";
                    }

                }

            }




            if (source == 3)
            {

                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                                sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM[dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by T.CPc desc";


                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM[dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   order by T.CPc desc";



                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM[dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by m.state desc";


                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM[dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   order by m.state desc";



                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM[dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.company like '%" + key + "%' order by jm.company";


                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM[dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   order by m.company desc";



                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by  JM.PUBLISHED desc";
                    }
                    else
                    {
                        sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8Jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=3  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by  JM.PUBLISHED desc";
                    }

                }



                }


            if (source == 4)
            {

                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by T.CPc desc";


                    }
                    else
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14 AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   order by T.CPc desc";



                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by m.state desc";


                    }
                    else
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   order by m.state desc";



                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.company like '%" + key + "%' order by jm.company desc";


                    }
                    else
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14  AND JM.ID=JS.ID and JS.StatusID= 1   order by jm.company desc";



                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by jm.published desc";
                    }
                    else
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_jobg8_nonIT_jobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referencenumber and jm.sourceid=14  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by jm.published desc";
                    }

                }

            }

            if (source == 35)
            {

                if (sort == "2")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + "SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   and JM.Title like '%" + key + "%' order by T.CPc desc";


                    }
                    else
                    {
                        sql = sql + "SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10     order by T.CPc desc";



                    }

                }
                else if (sort == "3")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + "SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   and JM.Title like '%" + key + "%' order by m.state desc";


                    }
                    else
                    {
                        sql = sql + "SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   order by m.state desc";



                    }
                }

                else if (sort == "4")
                {

                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + "SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10   and JM.company like '%" + key + "%' order by jm.company desc";


                    }
                    else
                    {
                        sql = sql + "SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10    order by jm.company desc";



                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(key))
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  and JM.Title like '%" + key + "%' order by jm.published desc";
                    }
                    else
                    {
                        sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPC as cpa FROM [dbo].[tbl_JobMaster] JM , [tbl_JobGetjobs_PR] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.job_reference and jm.sourceid=35  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by jm.published desc";
                    }

                }

            }




            if (source == 5)
            {

                sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, '' as cpa ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [Temp_tbl_AdzunaJobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.JobCode and jm.sourceid=5  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED desc";

              }

            if (source == 6)
            {
                sql = sql + " SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, '' as cpa ,t.cpc FROM[dbo].[tbl_JobMaster] JM , [Temp_tbl_AdzunaJobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.JobCode and jm.sourceid=6  AND JM.ID=JS.ID and JS.StatusID= 1 AND JM.Posted_at > getdate()-10  order by JM.PUBLISHED desc";

            }

            if (source == 23)
            {
                sql = sql + " SELECT TOP 2000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.CPA ,t.cpc  FROM [dbo].[tbl_JobMaster] JM , [tbl_joveojobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference=T.referenceNumber and jm.sourceid=23  AND JM.ID=JS.ID and JS.StatusID=1 AND JM.Posted_at > getdate()-12  ORDER BY  T.CPA DESC,JM.PUBLISHED desc  ";

            }

            if (source == 34)
            {
                sql = sql + "   SELECT TOP 3000 JM.ID, JM.Title, JM.Company, JM.City, JM.State,  CONVERT(varchar, JM.POSTED_AT, 23)  AS POSTEDDATE, CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate,T.CPC AS CPA, JM.Zip,  JM.SOURCEID FROM [dbo].[tbl_JobMaster] JM , [temp_tbl_JobGetjobs] T, [TBl_Job_Status] JS WHERE JM.Job_reference = T.job_reference and jm.sourceid = 34  AND JM.ID = JS.ID and JS.StatusID = 1  order by t.cpc desc";

            }
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobMaster>(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<JobMaster>>(list);
        }

        public Task<JobMaster> GetJobDetails(int source, string jobid)
        {
            var sql = "";
            if (source == 26)
            {
                sql = sql + " SELECT JM.ID, JM.Title, JM.Company, JM.City, JM.State, CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.DESCRIPTION, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_ClickTraderjobs T WHERE JM.Job_reference=T.Job_reference  AND T.STATUS='Active' and JM.ID='" + jobid +"'";
            }
            if (source == 1 || source==101)
            {
                sql = sql + " SELECT JM.ID, JM.Title, JM.Company, JM.City, JM.State, CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.DESCRIPTION, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference  AND T.STATUS='Active' and JM.ID='" + jobid + "'";
            }


            if (source == 30)
            {
                sql = sql + " SELECT JM.ID, JM.Title, JM.Company, JM.City, JM.State, CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.DESCRIPTION, T.CPC   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_APPCASTCPCJOBS T WHERE JM.Job_reference=T.Job_reference   and JM.ID='" + jobid + "'";
            }

            if (source == 9)
            {
                sql = sql + " SELECT JM.ID, JM.Title, JM.Company, JM.City, JM.State, CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.DESCRIPTION, t.cpc as cpa  FROM [dbo].[tbl_JobMaster] JM , tbl_RealMatchJobs T WHERE JM.Job_reference=T.Job_reference   and JM.ID='" + jobid + "'";
            }

            if (source == 8)
            {
                sql = sql + " SELECT JM.ID, JM.Title, JM.Company, JM.City, JM.State, CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.DESCRIPTION, t.cpc as cpa  FROM [dbo].[tbl_JobMaster] JM , tbl_Jobtargetjobs T WHERE JM.id=T.id   and JM.ID='" + jobid + "'";
            }

            if (source == 23)
            {
                sql = sql + " SELECT JM.ID, JM.Title, JM.Company, JM.City, JM.State, CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.DESCRIPTION  FROM [dbo].[tbl_JobMaster] JM , [tbl_joveojobs] T WHERE JM.Job_reference=T.referenceNumber and jm.sourceid=23    and JM.ID='" + jobid + "'";
            }
            

            if (source == 3 || source==34 || source==35)
            {
                sql = sql + "  Select  top 1  JM.ID,JM.TITLE,  JM.COMPANY, JM.CITY,   JM.STATE,   JM.ZIP,   JM.SOURCEID,   JD.DESCRIPTION  , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate ";
                sql = sql + "FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID and JM.ID='" + jobid +"'";
              
            }
            if (source == 5)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID  inner join  Temp_tbl_AdzunaJobs AD on AD.JobCode=Jm.Job_reference  and JM.ID='" + jobid + "'";
            
            }

            if (source == 6)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID  inner join  Temp_tbl_AdzunaJobs AD on AD.JobCode=Jm.Job_reference  and JM.ID='" + jobid + "'";
              
            }

          

            if (source == 2)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }
            if (source == 31)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }

            if (source == 24)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }
            if (source == 50)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }

            if (source == 51)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }

            if (source == 55)
            {
                sql = sql + " Select TOP 300 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }

            if (source == 10)
            {
                sql = sql + " Select TOP 1 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }
            if (source == 4)
            {
                sql = sql + " Select TOP 1 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }
            if (source == 60)
            {
                sql = sql + " Select TOP 1 JM.ID,    JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID    and JM.ID='" + jobid + "'";

            }


            if (source == 0 && !string.IsNullOrEmpty(jobid))
            {
                sql = sql + " Select  JM.ID, JM.TITLE,	JM.COMPANY,	JM.CITY, 	JM.STATE,	JM.ZIP,	JM.SOURCEID,	JD.DESCRIPTION , CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate   FROM tbl_JobMaster Jm inner join TBl_Job_Description JD on JD.ID=JM.ID   and JM.ID='" + jobid + "'";

            }


            var param = new DynamicParameters();
            var list = SqlMapper.QuerySingle<JobMaster>(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<JobMaster>(list);
        }


        public Task<IEnumerable<RangeModel>> GetPriceRanges(int source)
        {
            var queryParameters = new DynamicParameters();            
                queryParameters.Add("@Source", source);         

            var list = SqlMapper.Query<RangeModel>(_connectionFactory.GetConnection, "GetCpcRanges", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<RangeModel>>(list);
        }

        public Task<IEnumerable<CpcReport>> GetCpcReport(string fromdate,string todate)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@fromdate", fromdate);
            queryParameters.Add("@todate",todate);  

            var list = SqlMapper.Query<CpcReport>(_logConnectionFactory.GetConnection, "GetCpcwiseReport", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<CpcReport>>(list);
        }

        public Task<IEnumerable<CpcReport>> GetClickReport(string fromdate, string todate)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@fromdate", fromdate);
            queryParameters.Add("@todate", todate);

            var list = SqlMapper.Query<CpcReport>(_logConnectionFactory.GetConnection, "GetClickwiseReport", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<CpcReport>>(list);
        }


        public Task<IEnumerable<string>> GetDirectJobs()
        {
            
            var sql = "Select ID FROM TBL_DIRECTJOBS";

            var param = new DynamicParameters();
            var list = SqlMapper.Query<string>(_jobs4allConnectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<string>>(list);
        }

        public bool InsertDiceJobPost(DiceTrackerModel model)
        {
            /****** Script for SelectTopNRows command from SSMS  ******/
          

            var sql = "INSERT INTO DICETRACKER ([JobId] ,[UploadBy]  ,[Status]   ,[LastUpdate]) VALUES ( '" + model.JobId + "','" + model.UploadBy + "',1,'" + DateTime.Now + "')"; 
            var list = SqlMapper.Execute(_logConnectionFactory.GetConnection, sql, commandType: CommandType.Text);
            var result= Task.FromResult<int>(list).Result;
            return result > 0;
        }

        public List<DiceTrackerModel> GetDiceTracks()
        {
            var param = new DynamicParameters();
            var list = SqlMapper.Query<DiceTrackerModel>(_logConnectionFactory.GetConnection, "GETDicetracks", commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<DiceTrackerModel>>(list).Result.ToList();


        }
        public bool UpdateDiceTracker(DiceTrackerModel model)
        {
            /****** Script for SelectTopNRows command from SSMS  ******/
            var sql = "UPDATE DICETRACKER SET JOBID='" + model.JobId + "', UPLOADBY='" + model.UploadBy + "',LASTUPDATE='" + DateTime.Now + "'";
            sql = sql + "  WHERE SNO=" + model.SNo;
            //var sql = "INSERT INTO DICETRACKER ,[JobId] ,[UploadBy]  ,[Status]   ,[LastUpdate]) VALUES ( '" + model.JobId + "','" + model.UploadBy + "',1,'" + DateTime.Now + "')";
            var list = SqlMapper.Execute(_logConnectionFactory.GetConnection, sql, commandType: CommandType.Text);
            var result=Task.FromResult<int>(list).Result;
            return result > 0;
        }


        public Task<IEnumerable<EmailTrackModel>> GetEmailTrack(string day = "")
        {


            var list = SqlMapper.Query<TrafficModel>(_logConnectionFactory.GetConnection, "SELECT ShortName ,cost from Tbl_TrafficCharges");
            string currentdate = "";
            var queryParameters = new DynamicParameters();
            if (day == "Current")
            {
                // var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                currentdate = Convert.ToDateTime(DateTime.Now).ToShortDateString();
            }
            else if (day == "Previous")
            {
                // var cdate = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day;
                currentdate = DateTime.Now.AddDays(-1).ToShortDateString();


            }
            else
            {
                currentdate = Convert.ToDateTime(day).ToShortDateString();
            }

            var explist = SqlMapper.Query<EmailTrackModel>(_logConnectionFactory.GetConnection, "SELECT ID,EMAIL,TITLE,JOBID,TRACKDATE,[Ip] FROM EMAILTRACK WHERE TRACKDATE ='" + currentdate + "'");

           

            return Task.FromResult<IEnumerable<EmailTrackModel>>(explist);

        }




        #region Jobs Clicks


        #endregion 


    }
}


