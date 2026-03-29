using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.IdentityManagement;
using ItjobCafeApi.FeedsData.Infrastracture;
using ItjobCafeApi.FeedsData.Repositories.PaymentRepository;
using Dapper;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using ItjobCafeApi.Models.PaymentManagement;


namespace ItjobCafeApi.FeedsData.Repositories.PaymentRepository
{
    public class PackagesRepository:IPackagesRepository
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;
        public PackagesRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }

        //public Task<IEnumerable<PackagesModel>>GetJobPostingPackages(string Type)
        //{
        //    var queryParameters = new DynamicParameters();
        //    queryParameters.Add("@Type", Type);
        //    var list = SqlMapper.Query<PackagesModel>(_job4AllConnectionFactory.GetConnection, "Packages_List", queryParameters, commandType: CommandType.StoredProcedure);
        //    return Task.FromResult<IEnumerable<PackagesModel>>(list);
        //}





    }
}