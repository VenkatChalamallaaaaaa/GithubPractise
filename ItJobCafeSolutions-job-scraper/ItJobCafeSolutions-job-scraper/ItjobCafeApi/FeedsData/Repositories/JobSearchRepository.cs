using Dapper;
using ItjobCafeApi.FeedsData.Infrastracture;
using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public class JobSearchRepository : IJobSearchRepository
    {
       
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;
        
        public JobSearchRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }

        public Task<IEnumerable<JobMaster>> GetCurrentJobs(int source)
        {
            var sql = "";
            if (source == 1)
            {
                sql = sql + " SELECT TOP 100 JM.ID, JM.Title, JM.Company, JM.City, JM.State,JM.briefInfo,  CONVERT(varchar,JM.POSTED_AT, 23)  AS POSTEDDATE,   CONVERT(varchar, JM.PUBLISHED, 23) as PublishedDate, JM.Zip,  JM.SOURCEID, T.DESCRIPTION, T.CPA   FROM [dbo].[tbl_JobMaster] JM , temp_tbl_appcastjobs T WHERE JM.Job_reference=T.Job_reference AND T.appcast_category='Technology' AND T.STATUS='Active'  ORDER BY JM.PUBLISHED desc";

            }
         
            var param = new DynamicParameters();
            var list = SqlMapper.Query<JobMaster>(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<JobMaster>>(list);
        }

        public Task<IEnumerable<JobMaster>> GetSearchJobs(string keywords, string location)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Skills", keywords);
            queryParameters.Add("@Days", 100);
            queryParameters.Add("@State", location);
            var list = SqlMapper.Query<JobMaster>(_job4AllConnectionFactory.GetConnection, "Search_latestjobs", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<JobMaster>>(list);
        }

        public Task<IEnumerable<JobMaster>> GetSearchJobsByParttime(string keywords, string location)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Skills", keywords);
            queryParameters.Add("@Days", 100);
            queryParameters.Add("@State", location);
            var list = SqlMapper.Query<JobMaster>(_job4AllConnectionFactory.GetConnection, "Search_Parttime_Jobs", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<JobMaster>>(list);
        }

        public Task<IEnumerable<JobMaster>> GetSearchJobsByCategory(string category, string location="")
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@category", category);
            var list = SqlMapper.Query<JobMaster>(_job4AllConnectionFactory.GetConnection, "CatSearchJobs", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<JobMaster>>(list);
        }

        public Task<IEnumerable<StateModel>> GetStates()
        {
            var Sql = "SELECT State_Name as Abbreviation, State_LongName as Name from adm_state";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<StateModel>( _logConnectionFactory.GetConnection, Sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<StateModel>>(list);
        }


        public Task<JobDetail> GetJobDetailsJ4a(string JobId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@JobId", JobId);
             var list = SqlMapper.QueryFirstOrDefault<JobDetail>(_job4AllConnectionFactory.GetConnection, "GetJobDetails", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<JobDetail>(list);
        }

        public Task<JobDetail> GetJobDetailsFeeds(string JobId)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@JobId", JobId);
            var list = SqlMapper.QueryFirstOrDefault<JobDetail>(_connectionFactory.GetConnection, "GetJobDetails", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<JobDetail>(list);
        }

        public Task<IEnumerable<JobTitleModel>> GetJobTitle(string keyvalue)
        {
            var titleList = new List<JobTitleModel>();
            var Sql = "select * from GetTitles('" + keyvalue + "')";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<string>(_job4AllConnectionFactory.GetConnection, Sql, param, commandType: CommandType.Text);
            foreach (var item in list)
            {
                titleList.Add(new JobTitleModel() { Abbreviation = item.ToString(), Name = item.ToString() });
            }
            // return new Task<IEnumerable<JobTitleModel>>(titleList.t);
            return Task.FromResult<IEnumerable<JobTitleModel>>(titleList);
        }
  
        public Task<int> CreateLog(LogModel log)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@ID", log.Id);
            queryParameters.Add("@IP", log.IpAddress);
            queryParameters.Add("@Source", log.Source);
            queryParameters.Add("@Notes", log.Notes);
            queryParameters.Add("@UserId", log.userid);

            var success = SqlMapper.Execute(_logConnectionFactory.GetConnection, "SP_Insert_JobviewLog", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }


        public Task<int> CreateEmailTrack(EmailTrackModel emailTrack)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Email", emailTrack.Email);
            queryParameters.Add("@Title", emailTrack.Title);
            queryParameters.Add("@JobId", emailTrack.JobId);
            queryParameters.Add("@Ip", emailTrack.Ip);        

            var success = SqlMapper.Execute(_logConnectionFactory.GetConnection, "INSERT_EMAILTRACK", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

    }
}

