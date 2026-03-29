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

    public class JobSeekerRepository : IJobSeekerRepository
    {

        IConnectionFactory _connectionFactory;
        ILogConnectonFactory _logConnectionFactory;
        IItjobCafeConnectonFactory _itjcConnectionFactory;
        IJobs4allConnectionFactory _job4AllConnectionFactory;
        public JobSeekerRepository(IConnectionFactory connectionFactory, ILogConnectonFactory logConnectionFactory, IItjobCafeConnectonFactory itjobCafeConnectonFactory, IJobs4allConnectionFactory job4AllConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _logConnectionFactory = logConnectionFactory;
            _itjcConnectionFactory = itjobCafeConnectonFactory;
            _job4AllConnectionFactory = job4AllConnectionFactory;
        }

        public Task<int> CreateContact(ContactModel contactModel)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@First_Name", contactModel.FirstName);
            queryParameters.Add("@Last_Name", contactModel.LastName);
            queryParameters.Add("@Phone", contactModel.Phone);
            queryParameters.Add("@Email", contactModel.Email);
            queryParameters.Add("@Message", contactModel.Message);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_Contact", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

        public Task<int> CreateJobSeeker(JobSeekerModel jobSeekerModel)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@CandiateRefId", Guid.NewGuid().ToString());
            queryParameters.Add("@First_Name", jobSeekerModel.First_Name);
            queryParameters.Add("@Last_Name", jobSeekerModel.Last_Name);
            queryParameters.Add("@Email", jobSeekerModel.Email);
            queryParameters.Add("@StateID", jobSeekerModel.StateID);
            queryParameters.Add("@City", jobSeekerModel.City);
            queryParameters.Add("@Zip", jobSeekerModel.Zip);
            queryParameters.Add("@FileType", jobSeekerModel.First_Name);
            queryParameters.Add("@JobTitle", jobSeekerModel.JobTitle);
            queryParameters.Add("@Resume", jobSeekerModel.Resume);
            queryParameters.Add("@Phone", jobSeekerModel.Phone);
            queryParameters.Add("@ResumeName", jobSeekerModel.ResumeName);



            queryParameters.Add("@Status", 1);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_JobSeekar", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }

        public Task<int> IsJobSeekerExists(string emailid)
        {

            var Sql = "SELECT count(*) from  tbl_JobSeekar where email='" + emailid + "'";
            var param = new DynamicParameters();
            var list = SqlMapper.ExecuteScalar<int>(_itjcConnectionFactory.GetConnection, Sql, param, commandType: CommandType.Text);
            return Task.FromResult<int>(list);

        }

        public Task<int> Addresume(ResumeDetail addresModel)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Userid", addresModel.UserId);
            queryParameters.Add("@@Refid", addresModel.RefId);
            queryParameters.Add("@JobTitle", addresModel.JobTitle);
            queryParameters.Add("@Skills", addresModel.Skills);
            queryParameters.Add("@Resume", addresModel.Resume);
            queryParameters.Add("@DocType", addresModel.DocType);
            queryParameters.Add("@ResumeName", addresModel.ResumeName);
            queryParameters.Add("@Status", 1);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Add_Resume", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }




        public Task<int> CreateJobSeekerReg(JobseekerRegistration jobSeekerRegModel)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Userid", jobSeekerRegModel.Userid);
            queryParameters.Add("@RefId", jobSeekerRegModel.RefId);
            queryParameters.Add("@JobTitle", jobSeekerRegModel.JobTitle);
            queryParameters.Add("@MobileNo", jobSeekerRegModel.MobileNo);
            queryParameters.Add("@City", jobSeekerRegModel.City);
            queryParameters.Add("@State", jobSeekerRegModel.SelectedStateID);
            queryParameters.Add("@Zip", jobSeekerRegModel.Zip);
            queryParameters.Add("@Type", jobSeekerRegModel.Type);
            queryParameters.Add("@Education", jobSeekerRegModel.Education);
            queryParameters.Add("@Experience", jobSeekerRegModel.Experience);
            queryParameters.Add("@WorkAuthorization", jobSeekerRegModel.WorkAuthorization);
            queryParameters.Add("@PrimarySkills", jobSeekerRegModel.PrimarySkills);
            queryParameters.Add("@Resume", jobSeekerRegModel.Resume);
            queryParameters.Add("@DocType", jobSeekerRegModel.DocType);
            queryParameters.Add("@ResumeName", jobSeekerRegModel.ResumeName);
            queryParameters.Add("@Status", 1);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Insert_JobseekerRegister", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }


        public Task<JobseekerRegistration> GetJobseekerDetails(string userid)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@userid", userid);
            var list = SqlMapper.QueryFirstOrDefault<JobseekerRegistration>(_job4AllConnectionFactory.GetConnection, "GetJobseekerDetails", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<JobseekerRegistration>(list);
        }

        public Task<int> UpdateJSDetails(JobseekerRegistration jobSeekerRegModel)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Userid", jobSeekerRegModel.Userid);
            queryParameters.Add("@JobTitle", jobSeekerRegModel.JobTitle);
            queryParameters.Add("@MobileNo", jobSeekerRegModel.MobileNo);
            queryParameters.Add("@City", jobSeekerRegModel.City);
            queryParameters.Add("@State", jobSeekerRegModel.SelectedStateID);
            queryParameters.Add("@Zip", jobSeekerRegModel.Zip);
            queryParameters.Add("@Type", jobSeekerRegModel.Type);
            queryParameters.Add("@Education", jobSeekerRegModel.Education);
            queryParameters.Add("@Experience", jobSeekerRegModel.Experience);
            queryParameters.Add("@WorkAuthorization", jobSeekerRegModel.WorkAuthorization);
            queryParameters.Add("@PrimarySkills", jobSeekerRegModel.PrimarySkills);           
            queryParameters.Add("@Status", 1);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Update_JobsekeerDetails", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }





        public Task<int> ModifyResumeDetails(ResumeDetail resumeDetail)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@Userid", resumeDetail.UserId);
            queryParameters.Add("@@Refid", resumeDetail.RefId); 
            queryParameters.Add("@JobTitle", resumeDetail.JobTitle);            
            queryParameters.Add("@Skills", resumeDetail.Skills);
            queryParameters.Add("@Resume", resumeDetail.Resume);
            queryParameters.Add("@DocType", resumeDetail.DocType);
            queryParameters.Add("@ResumeName", resumeDetail.ResumeName);
            queryParameters.Add("@Status", resumeDetail.Status);
            var success = SqlMapper.Execute(_job4AllConnectionFactory.GetConnection, "Update_ResumeDetails", queryParameters, commandType: CommandType.StoredProcedure);
            return Task.FromResult<int>(success);
        }



        public DashboardModel GetDashboard(string userId)
        {
            var dashboard = new DashboardModel();
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@userid", userId);
            var jobProfile = SqlMapper.QueryFirstOrDefault<JobseekerRegistration>(_job4AllConnectionFactory.GetConnection, "GetJobseekerDetails", queryParameters, commandType: CommandType.StoredProcedure);

            var jobDetails = SqlMapper.Query<ResumeDetail>(_job4AllConnectionFactory.GetConnection, "GetResumeDetails", queryParameters, commandType: CommandType.StoredProcedure);

            dashboard.Profile = jobProfile;
            dashboard.ResumeDetails = jobDetails.ToList();
            return dashboard;
        }

        public ResumeDetail GetResumeDetail(string RefId)
        {
            var dashboard = new DashboardModel();
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RefId", RefId);          
            var jobDetails = SqlMapper.QueryFirstOrDefault<ResumeDetail>(_job4AllConnectionFactory.GetConnection, "GetResume", queryParameters, commandType: CommandType.StoredProcedure);
            return jobDetails;          
          
        }


        public ResumeDetail DelteteResumeDetail(string RefId)
        {
            var dashboard = new DashboardModel();
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@RefId", RefId);
            var resDetails = SqlMapper.QueryFirstOrDefault<ResumeDetail>(_job4AllConnectionFactory.GetConnection, "DeleteResume", queryParameters, commandType: CommandType.StoredProcedure);
            return resDetails;

        }

    }



}