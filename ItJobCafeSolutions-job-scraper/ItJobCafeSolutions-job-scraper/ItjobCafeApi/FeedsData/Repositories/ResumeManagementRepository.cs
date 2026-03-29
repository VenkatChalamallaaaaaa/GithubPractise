using ItjobCafeApi.FeedsData.Infrastracture;
using System;
using System.Collections.Generic;
using Dapper;
using System.Threading.Tasks;
using System.Data;
using ItjobCafeApi.FeedsData.Entities;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.ResumeManagement;

namespace ItjobCafeApi.FeedsData.Repositories
{
    public class ResumeManagementRepository:IResumeManagementRepository
    {
        IAlertServerConnectionFactory _connectionFactory;       

        public ResumeManagementRepository(IAlertServerConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;           
        }

        public Task<IEnumerable<ResumeUploadModel>> GetPendingResumes(string username)
        {
            string sql = string.Empty;
            if (username == "KARUNAKAR" || username == "DILSHAD")
            {
                sql = "SELECT TOP 10 [sno] ,[EmailId] ,[FullName] ,[Stateid] ,[city],[ContactNumber],[CreatedDate] as Datetime FROM EXTERNAL_RESUMES where flag1=1";
            }
            else
            {
                sql = "SELECT TOP 10 [sno] ,[EmailId] ,[FullName] ,[Stateid] ,[city],[ContactNumber],[CreatedDate] as Datetime FROM EXTERNAL_RESUMES where flag1=2 and AssingedTo='"+ username+"'";
            }
            var param = new DynamicParameters();
                 var list = SqlMapper.Query<ResumeUploadModel>(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<IEnumerable<ResumeUploadModel>>(list);
        }

        public Task<ResumeTextModel> GetResumeDetail(int sno)
        {
            var param = new DynamicParameters();
            string sql = "SELECT  EMAILID,SKILLS AS ALLSKILLS, TEXT_RESUME,jobCategory FROM EXTERNAL_RESUMES WHERE SNO=" + sno;
            var textModel = SqlMapper.QueryFirstOrDefault<ResumeTextModel>(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<ResumeTextModel>(textModel);
        }

        public Task<int> GetUploadCount(string  username)
        {
            var param = new DynamicParameters();
            string sql = "SELECT count(*) FROM EXTERNAL_RESUMES WHERE UPLOADBY='" + username+"'";
            var textModel = SqlMapper.QueryFirstOrDefault<int>(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<int>(textModel);
        }

        public Task<int> UpdateResume(ResumeUploadModel resumeUploadModel)
        {
            var param = new DynamicParameters();
            string sql = "UPDATE EXTERNAL_RESUMES  set SKILLS ='" + resumeUploadModel.Skills + "',";
             sql = sql + "FULLNAME='" + resumeUploadModel.FullName + "',";
            sql = sql + "Stateid='" + resumeUploadModel.Stateid + "',";
            sql = sql + "jobtitle='" + resumeUploadModel.JobTitle + "',";
            sql = sql + "CITY='" + resumeUploadModel.City + "',";
            sql = sql + "ContactNumber='" + resumeUploadModel.Phone + "',";
            sql = sql + "UPLOADBY='" + resumeUploadModel.UpdatedBy + "',";
            sql = sql + "zip='" + resumeUploadModel.Zip + "',  flag1=3,";
            sql = sql + "JobCategory='" + resumeUploadModel.JobCategory + "'";            
            sql = sql + "  WHERE EMAILID='" + resumeUploadModel.EmailID + "' and sno=" + resumeUploadModel.sno;
            var textModel = SqlMapper.Execute(_connectionFactory.GetConnection, sql, param, commandType: CommandType.Text);
            return Task.FromResult<int>(textModel);

            
        }

    }
}