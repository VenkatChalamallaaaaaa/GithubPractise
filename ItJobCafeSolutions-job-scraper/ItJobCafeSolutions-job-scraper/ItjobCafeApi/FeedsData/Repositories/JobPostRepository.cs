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
    public class JobPostRepository: IJobPostRepository
    {
      
        IJobs4allConnectionFactory _job4AllConnectionFactory;
        public JobPostRepository(IJobs4allConnectionFactory job4AllConnectionFactory)
        {           
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }

        public Task<int> CreateJobPostDetail(JobPostModel jobPostModel)
        {
            Byte[] imgtype = { 0 };
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@JobPostRefId",jobPostModel.JobPostRefId);
            queryParameters.Add("@Title", jobPostModel.Title);
            queryParameters.Add("@Skills", jobPostModel.Skills);
            queryParameters.Add("@Joblocation", jobPostModel.JobLocation);
            queryParameters.Add("@JobType", jobPostModel.JobType);
            queryParameters.Add("@Description", jobPostModel.Description);
            queryParameters.Add("@CompanyName", jobPostModel.CompanyName);
            queryParameters.Add("@CompanyUrl", jobPostModel.CompanyUrl);
            queryParameters.Add("@JobUrl", jobPostModel.JobUrl);            
            queryParameters.Add("@JobEmail", jobPostModel.JobEmail);
            queryParameters.Add("@JobCategory", jobPostModel.JobCategory);
            queryParameters.Add("@Companylogo", imgtype);
            queryParameters.Add("@UserID", jobPostModel.UserID);
            queryParameters.Add("@PostedDate", jobPostModel.Posteddate);
            queryParameters.Add("@PostedDate", jobPostModel.Posteddate);
            queryParameters.Add("@JobStatus",1);
            queryParameters.Add("@LastModifiedDate", jobPostModel.LastUpdatedDate);
            queryParameters.Add("@City", jobPostModel.City);
            queryParameters.Add("@State", jobPostModel.State);
            queryParameters.Add("@Zip", jobPostModel.Zip);
            queryParameters.Add("@HowToAply", jobPostModel.HowToAply);
            queryParameters.Add("@Duration", jobPostModel.Duration);
            queryParameters.Add("@DurationType", jobPostModel.DurationType);
            queryParameters.Add("@WorkAuthorization", jobPostModel.WorkAuthorization);
            queryParameters.Add("@Compensation", jobPostModel.Compensation);
            queryParameters.Add("@PaymentType", jobPostModel.PaymentType);
            queryParameters.Add("@OtherInstructions", jobPostModel.OtherInstructions);
            queryParameters.Add("@posted_url", jobPostModel.posted_url);




            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_JobPostDetail", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

       

        public Task<int> UpdateJobPostDetail(JobPostModel jobPostModel)
        {
            Byte[] imgtype = { 0 };
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@JobPostRefId", jobPostModel.JobPostRefId);
            queryParameters.Add("@Title", jobPostModel.Title);
            queryParameters.Add("@Skills", jobPostModel.Skills);
            queryParameters.Add("@Joblocation", jobPostModel.JobLocation);
            queryParameters.Add("@JobType", jobPostModel.JobType);
            queryParameters.Add("@Description", jobPostModel.Description);
            queryParameters.Add("@CompanyName", jobPostModel.CompanyName);
            queryParameters.Add("@CompanyUrl", jobPostModel.CompanyUrl);
            queryParameters.Add("@JobUrl", jobPostModel.JobUrl);
            queryParameters.Add("@JobEmail", jobPostModel.JobEmail);
            queryParameters.Add("@JobCategory", jobPostModel.JobCategory);
            queryParameters.Add("@Companylogo", imgtype);
            queryParameters.Add("@UserID", jobPostModel.UserID);
            queryParameters.Add("@PostedDate", jobPostModel.Posteddate);
            queryParameters.Add("@PostedDate", jobPostModel.Posteddate);
            queryParameters.Add("@JobStatus", jobPostModel.JobStatus);
            queryParameters.Add("@LastModifiedDate", jobPostModel.LastUpdatedDate);
            queryParameters.Add("@City", jobPostModel.City);
            queryParameters.Add("@State", jobPostModel.State);
            queryParameters.Add("@Zip", jobPostModel.Zip);
            queryParameters.Add("@HowToAply", jobPostModel.HowToAply);
            queryParameters.Add("@Duration", jobPostModel.Duration);
            queryParameters.Add("@DurationType", jobPostModel.DurationType);
            queryParameters.Add("@WorkAuthorization", jobPostModel.WorkAuthorization);
            queryParameters.Add("@Compensation", jobPostModel.Compensation);
            queryParameters.Add("@PaymentType", jobPostModel.PaymentType);
            queryParameters.Add("@OtherInstructions", jobPostModel.OtherInstructions);
            queryParameters.Add("@Status", Convert.ToInt16(jobPostModel.Status));  
            

             var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Update_JobPostDetail", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }


       

        public Task<int> UpdateDirectJob(JobMaster jobPostModel)
        {
            Byte[] imgtype = { 0 };
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@ID", jobPostModel.ID);
            queryParameters.Add("@COMPANY", jobPostModel.Title);
            queryParameters.Add("@USER", "");
            queryParameters.Add("@TITLE", jobPostModel.Title);          

            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_Directjob", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }



        public Task<IEnumerable<JobPostModel>> GetJobPostDetails(string userid)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@userid", userid);
            var list = SqlMapper.Query<JobPostModel>(_job4AllConnectionFactory.GetConnection, "GetJobPost", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<IEnumerable<JobPostModel>>(list);

        }

        public Task<JobPostModel> GetJobDetail(string jobRefId)
        {

            var queryParameters = new DynamicParameters();
            queryParameters.Add("@JobPostRefId", jobRefId);
            var list = SqlMapper.QueryFirstOrDefault<JobPostModel>(_job4AllConnectionFactory.GetConnection, "GetJobDetails", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<JobPostModel>(list);

        }
    }
}


