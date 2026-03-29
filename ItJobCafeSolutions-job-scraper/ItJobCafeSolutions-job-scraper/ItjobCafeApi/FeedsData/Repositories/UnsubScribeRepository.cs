using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models;
using ItjobCafeApi.FeedsData.Infrastracture;
using System.Threading.Tasks;
using Dapper;
using System.Data;
using System.Data.SqlClient;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public class UnsubScribeRepository:IUnsubScribeRepository 
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;

        public UnsubScribeRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }

        public Task<int> UnsubscibeEmailInsert(UnsubscribeModel unsubscribeModel)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Emailid", unsubscribeModel.Emailid);
            queryParameters.Add("@ResponsCode", unsubscribeModel.SelectedResponsCode);
            queryParameters.Add("@Type", unsubscribeModel.Type);            
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_UnsubEmail", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

        public Task<IEnumerable<UnSubReasonsModel>>GetReasons()
        {
            var Sql = "SELECT Reasonid,ReasonName from tbl_UnsubReasons";
            var param = new DynamicParameters();
            var list = SqlMapper.Query<UnSubReasonsModel>(_job4AllConnectionFactory.GetConnection, Sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<UnSubReasonsModel>>(list);
        }

    }
}