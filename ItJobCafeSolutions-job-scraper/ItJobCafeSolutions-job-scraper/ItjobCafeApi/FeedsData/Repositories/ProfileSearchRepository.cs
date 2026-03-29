using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models;
using Dapper;
using ItjobCafeApi.FeedsData.Infrastracture;
using System.Data;
using System.Threading.Tasks;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public class ProfileSearchRepository : IProfileSearchRepository
    {

        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;
        IGodaddyTserverConnectionString _godaddyTserverConnectionFactory;



        public ProfileSearchRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory, IGodaddyTserverConnectionString godddyconnectioFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
            _godaddyTserverConnectionFactory = godddyconnectioFactory;
        }

        public Task<IEnumerable<ProfilesSearchModel>> GetResumes(string Keyword, string Location)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Keyword", Keyword);
            queryParameters.Add("@Location", Location);
            var list = SqlMapper.Query<ProfilesSearchModel>(_godaddyTserverConnectionFactory.GetConnection, "ResumeSearch", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<ProfilesSearchModel>>(list);
        }


        public ProfilesSearchModel GetDetailResume(string ResumeIdentity)
        {            
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@ResumeIdentity", ResumeIdentity.Trim());
            var resDetails = SqlMapper.QueryFirstOrDefault<ProfilesSearchModel>(_godaddyTserverConnectionFactory.GetConnection, "GetResumeCopy", queryParameters, commandType: CommandType.StoredProcedure);
            return resDetails;

        }


    }
}