using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models;
using ItjobCafeApi.FeedsData.Infrastracture;
using Dapper;
using System.Data;
using System.Data.SqlClient;
using ItjobCafeApi.Models.Blogs;
using System.Threading.Tasks;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public class BlogCommentsRepository :IBlogCommentsRepository 
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;

        public BlogCommentsRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }

        public Task<int> BlogSubscriberEmail(Models.BlogsubscriberInsert blogsubEmail)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@EmailID", blogsubEmail.Emailid);
            queryParameters.Add("@source", blogsubEmail.Source);
            queryParameters.Add("@Ip ", blogsubEmail.Ip);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "blog_SubscribersInsert", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

        public Task<int> BlogComments(BlogCommentsModel blogComments)
        {
            throw new NotImplementedException();
        }
    }



}