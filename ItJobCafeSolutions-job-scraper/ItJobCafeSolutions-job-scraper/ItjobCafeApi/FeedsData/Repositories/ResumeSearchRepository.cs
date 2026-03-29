using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.FeedsData.Infrastracture;
using ItjobCafeApi.Models;
using Dapper;
using System.Threading.Tasks;
using System.Data;



namespace ItjobCafeApi.FeedsData.Repositories
{
    public class ResumeSearchRepository :IResumeSearchRepository
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;

        public ResumeSearchRepository(IConnectionFactory connectionFactory,ILogConnectonFactory logConnectionFactory,IItjobCafeConnectonFactory itjobCafeConnectonFactory,IJobs4allConnectionFactory jobs4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = jobs4AllConnectionFactory;

        }

        public Task<IEnumerable<ResumeSearchModel>>Resumes(string keyword, string State)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Userid", "");
            queryParameters.Add("@Keyword", keyword);
            queryParameters.Add("@ExcludeKeyword", "");
            queryParameters.Add("@State", State);
            queryParameters.Add("@WillingtoRelocate", "");
            queryParameters.Add("@WorkAuth", "");
            queryParameters.Add("@Telecom", "");
            queryParameters.Add("@EmpType", "");
            queryParameters.Add("@Days","");
            queryParameters.Add("@Education", "");
            var list = SqlMapper.Query<ResumeSearchModel>(_itjcConnectionFactory.GetConnection, "EmployerSearchProfiles_Admin", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<ResumeSearchModel>>(list);
        }
        public Task<IEnumerable<StateModel>> GetStates()
        {
            var Sql = "SELECT State_Name as Abbreviation, State_LongName as Name from adm_state";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<StateModel>(_itjcConnectionFactory.GetConnection, Sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<StateModel>>(list);
        }


    }
}