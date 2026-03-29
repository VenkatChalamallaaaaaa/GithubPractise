using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models.Blogs;
using ItjobCafeApi.FeedsData.Infrastracture;
using System.Threading.Tasks;
using Dapper;
using System.Data;
using System.Data.SqlClient;


namespace ItjobCafeApi.FeedsData.Repositories
{
    public class BlogsAdminRepository : IBlogAdminRepository
    {
        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;


        public BlogsAdminRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }


        public Task<int> PostArticleAdmin(BlogsAdminModel blogsAdminModel)
        {
            if (blogsAdminModel.Sno > 0)
            {
                var queryParameters = new DynamicParameters();
                queryParameters.Add("@Sno", blogsAdminModel.Sno);
                queryParameters.Add("@Title", blogsAdminModel.Title);
                queryParameters.Add("@keywords", blogsAdminModel.keywords);
                queryParameters.Add("@Description", blogsAdminModel.Description);
                queryParameters.Add("@Author  ", blogsAdminModel.Author);
                queryParameters.Add("@imagepath  ", blogsAdminModel.file);
                queryParameters.Add("@Details ", blogsAdminModel.Details);
                queryParameters.Add("@Meta", blogsAdminModel.MetaDescription);
                queryParameters.Add("@Status", blogsAdminModel.Status);
                var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Edit_blgArt", queryParameters, commandType: CommandType.StoredProcedure);
                return Task.FromResult<int>(success);
            }
            else
            {
                var queryParameters = new DynamicParameters();
                queryParameters.Add("@Title", blogsAdminModel.Title);
                queryParameters.Add("@keywords", blogsAdminModel.keywords);
                queryParameters.Add("@Description", blogsAdminModel.Description);
                queryParameters.Add("@Author  ", blogsAdminModel.Author);
                queryParameters.Add("@imagepath  ", blogsAdminModel.file);
                queryParameters.Add("@Details ", blogsAdminModel.Details);
                queryParameters.Add("@Meta", blogsAdminModel.MetaDescription);
                queryParameters.Add("@Status", blogsAdminModel.Status);
                var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_blgArt", queryParameters, commandType: CommandType.StoredProcedure);
                return Task.FromResult<int>(success);
            }

        }





        public int DeleteArticle(int Sno)      
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Sno", Sno);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Delete_blgArt", queryParameters, commandType: CommandType.StoredProcedure);
            return success;




        }
    }
}