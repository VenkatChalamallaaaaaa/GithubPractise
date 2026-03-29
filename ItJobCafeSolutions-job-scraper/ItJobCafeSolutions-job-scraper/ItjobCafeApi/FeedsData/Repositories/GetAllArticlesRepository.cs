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


namespace ItjobCafeApi.FeedsData.Repositories
{
    public class GetAllArticlesRepository:IGetAllArticlesRepository 
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;

        public GetAllArticlesRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }


        public Task<IEnumerable<BlogModel>> GetArticleDetails(string IP, string TypeofView, string BId,string useragent,string refer)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Ipaddress", IP);
            queryParameters.Add("@TypeofView", TypeofView);
            queryParameters.Add("@BId", BId);
            queryParameters.Add("@useragent", useragent);
            queryParameters.Add("@refer", refer);

            var list = SqlMapper.Query<BlogModel>(_job4AllConnectionFactory.GetConnection, "GetJ4ArticleDetails_latest", queryParameters, commandType: CommandType.StoredProcedure);
            //Status= "Sucess";
            return Task.FromResult<IEnumerable<BlogModel>>(list);

        }


        public Task<IEnumerable<BlogModel>> GetCurrentArticles(string Cnt)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Cnt", Cnt);
            var list = SqlMapper.Query<BlogModel>(_job4AllConnectionFactory.GetConnection, "GetArticleInfo", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<BlogModel>>(list);
        }

        public Task<int> BlogSubscriberEmail(InsertBlogsubscriberEmail blogsubEmail)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@EmailID", blogsubEmail.Emailid);
            queryParameters.Add("@source", "ArticlesList");
            queryParameters.Add("@Ip ", blogsubEmail.Ip);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "blog_SubscribersInsert", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

        public Task<int> BlogComments(InsertBlogComments blogComments)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Bid", blogComments.Bid);
            queryParameters.Add("@Name", blogComments.Name);
            queryParameters.Add("@Emailid", blogComments.Email);
            queryParameters.Add("@Comment ", blogComments.Comments);
            queryParameters.Add("@IpAddress ", blogComments.IpAddress);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Blog_InsertComment", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }


    }
}