using Dapper;
using ItjobCafeApi.FeedsData.Infrastracture;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.Blogs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using ItjobCafeApi.Providers; 

namespace ItjobCafeApi.FeedsData.Repositories
{
    public class GetArticleDetailsRepository : IGetArticlesDetailsRepository
    {

        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;

        public GetArticleDetailsRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }

        public Task<IEnumerable<BlogModel>> GetArticleDetails(string IP, string TypeofView, string BId)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Ipaddress", IP);
            queryParameters.Add("@TypeofView", TypeofView);
            queryParameters.Add("@BId", BId);           
            var list = SqlMapper.Query<BlogModel>(_job4AllConnectionFactory.GetConnection, "GetJ4ArticleDetails", queryParameters, commandType: CommandType.StoredProcedure);
            //Status= "Sucess";
            return Task.FromResult<IEnumerable<BlogModel>>(list);
            
        }

        public Task<int> BlogSubArtDetaEmail(InsertBlogsubscriberEmail blogsubEmail)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@EmailID", blogsubEmail.Emailid);
            queryParameters.Add("@source", "ArticlesList");
            queryParameters.Add("@Ip ", blogsubEmail.Ip);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "blog_SubscribersInsert", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

       



    }
}