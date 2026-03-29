using Dapper;
using ItjobCafeApp.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace ItjobCafeApp.DataLayer
{
    public class SqlHelper: DapperConnection11
    {
        string conStrItjc = string.Empty;
        string conStrFeeder = string.Empty;
        string conStrSono = string.Empty;

        public SqlHelper()
        {
            try
            {

                conStrSono = ConfigurationManager.AppSettings["ALERT_SERVER"];

            }
            catch (Exception)
            {
                //todo error handling  mechanism
                throw;
            }
        }

        public string GetFeederConnection()
        {
            return conStrFeeder;
        }

        public string GetItjcConnection()
        {
            return conStrItjc;
        }

        public string GetSonuConnection()
        {
            return conStrSono;
        }
        

        public IEnumerable<ResumeUploadModel> GetPendingResumes(string username)
        {
            List<ResumeUploadModel> modellist = new List<ResumeUploadModel>();
            string sql = string.Empty;
            if (username == "KARUNAKAR" || username == "DILSHAD")
            {
                sql = "SELECT TOP 10 [sno] ,[EmailId] ,[FullName] ,[Stateid] ,[city],[ContactNumber],[CreatedDate] as Datetime FROM EXTERNAL_RESUMES where flag1=1";
            }
            else
            {
                sql = "SELECT TOP 10 [sno] ,[EmailId] ,[FullName] ,[Stateid] ,[city],[ContactNumber],[CreatedDate] as Datetime FROM EXTERNAL_RESUMES where flag1=2 and AssingedTo='" + username + "'";
            }

           var ds= GetLaetstUpdateRecords(GetSonuConnection(), sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    var sno = row["sno"].ToString();
                    var emailid = row["EmailId"].ToString();
                    var createdDate = row["Datetime"].ToString();
                    
                    modellist.Add(new ResumeUploadModel()
                                        {
                        EmailID=emailid,
                        sno=Convert.ToInt32(sno),
                        DateTime=Convert.ToDateTime(createdDate)

                    }
                    );
                }
            }


            return modellist;
            //var param = new DynamicParameters();
            //var list = SqlMapper.Query<ResumeUploadModel>(DapperConnection, sql, param, commandType: CommandType.Text);
            //return list;
        }


        public IEnumerable<ResumeUploadModel> GetPendingCitizenUpload(string username)
        {

            List<ResumeUploadModel> modellist = new List<ResumeUploadModel>();
            string sql = string.Empty;
            if (username == "KARUNAKAR" || username == "DILSHAD")
            {
                sql = "SELECT TOP 10 [sno] ,[EmailId] ,[FullName] ,[Stateid] ,[city],[ContactNumber],[CreatedDate] as Datetime FROM EXTERNAL_RESUMES3 where flag1=1";
            }
            else
            {
                sql = "SELECT TOP 10 [sno] ,[EmailId] ,[FullName] ,[Stateid] ,[city],[ContactNumber],[CreatedDate] as Datetime FROM EXTERNAL_RESUMES3 where IsIndian is null  and  flag1=3 and AssingedTo='" + username + "'";
            }

            var ds = GetLaetstUpdateRecords(GetSonuConnection(), sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    var sno = row["sno"].ToString();
                    var emailid = row["EmailId"].ToString();
                    var createdDate = row["Datetime"].ToString();

                    modellist.Add(new ResumeUploadModel()
                    {
                        EmailID = emailid,
                        sno = Convert.ToInt32(sno),
                        DateTime = Convert.ToDateTime(createdDate)

                    }
                    );
                }
            }


            return modellist;
            //var param = new DynamicParameters();
            //var list = SqlMapper.Query<ResumeUploadModel>(DapperConnection, sql, param, commandType: CommandType.Text);
            //return list;
        }


        public IEnumerable<ResumeUploadModel> GetPendingResumescb(string username)
        {
            List<ResumeUploadModel> modellist = new List<ResumeUploadModel>();
            string sql = string.Empty;
          
                sql = "SELECT TOP 10 [sno] ,[EmailId] ,[FullName] ,[Stateid] ,[city],[ContactNumber],[CreatedDate] as Datetime FROM MON_RESUMES where flag1=2 and AssingedTo='" + username + "'";
            

            var ds = GetLaetstUpdateRecords(GetSonuConnection(), sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    var sno = row["sno"].ToString();
                    var emailid = row["EmailId"].ToString();
                    var createdDate = row["Datetime"].ToString();

                    modellist.Add(new ResumeUploadModel()
                    {
                        EmailID = emailid,
                        sno = Convert.ToInt32(sno),
                        DateTime = Convert.ToDateTime(createdDate)

                    }
                    );
                }
            }


            return modellist;
            //var param = new DynamicParameters();
            //var list = SqlMapper.Query<ResumeUploadModel>(DapperConnection, sql, param, commandType: CommandType.Text);
            //return list;
        }

        public ResumeTextModel GetResumeDetailCB(int sno)
        {
            var textModel = new ResumeTextModel();

            string sql = "SELECT  EMAILID,SKILLS AS ALLSKILLS, TEXT_RESUME,jobCategory FROM MON_RESUMES WHERE SNO=" + sno;
            var ds = GetLaetstUpdateRecords(GetSonuConnection(), sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    var emailid = row["EMAILID"].ToString();
                    var skills = row["ALLSKILLS"].ToString();
                    var textResume = row["TEXT_RESUME"].ToString();
                    var jobcategory = row["jobCategory"].ToString();
                    textModel.Emailid = emailid;
                    textModel.ALLSKILLS = skills;
                    textModel.Text_Resume = textResume;
                    textModel.jobCategory = jobcategory;

                }
            }
            return textModel;

        }


        public ResumeTextModel GetResumeDetailCBCitizen(int sno)
        {
            var textModel = new ResumeTextModel();

            string sql = "SELECT  EMAILID,SKILLS AS ALLSKILLS, TEXT_RESUME,jobCategory FROM EXTERNAL_RESUMES3 WHERE SNO=" + sno;
            var ds = GetLaetstUpdateRecords(GetSonuConnection(), sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {

                    var emailid = row["EMAILID"].ToString();
                    var skills = row["ALLSKILLS"].ToString();
                    var textResume = row["TEXT_RESUME"].ToString();
                    var jobcategory = row["jobCategory"].ToString();
                    textModel.Emailid = emailid;
                    textModel.ALLSKILLS = skills;
                    textModel.Text_Resume = textResume;
                    textModel.jobCategory = jobcategory;

                }
            }
            return textModel;

        }



        public ResumeTextModel GetResumeDetail(int sno)
        {
            var textModel = new ResumeTextModel();
           
            string sql = "SELECT  EMAILID,SKILLS AS ALLSKILLS, TEXT_RESUME,jobCategory FROM EXTERNAL_RESUMES WHERE SNO=" + sno;
            var ds = GetLaetstUpdateRecords(GetSonuConnection(), sql);
            if (ds.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                   
                    var emailid = row["EMAILID"].ToString();
                    var skills = row["ALLSKILLS"].ToString();
                    var textResume = row["TEXT_RESUME"].ToString();
                    var jobcategory = row["jobCategory"].ToString();
                    textModel.Emailid = emailid;
                    textModel.ALLSKILLS = skills;
                    textModel.Text_Resume = textResume;
                    textModel.jobCategory = jobcategory;                  
                   
                }
            }
            return textModel;

        }

        public int GetUploadCount(string username)
        {
            var param = new DynamicParameters();
            string sql = "SELECT count(*) FROM EXTERNAL_RESUMES WHERE UPLOADBY='" + username + "'";
            //var textModel = SqlMapper.QueryFirstOrDefault<int>(DapperConnection, sql, param, commandType: CommandType.Text);

           var count= ExecuteScalar(GetSonuConnection(), sql);
            return count;
        }

        public int GetUploadCountcb(string username)
        {
            var param = new DynamicParameters();
            string sql = "SELECT count(*) FROM MON_RESUMES WHERE UPLOADBY='" + username + "'";
            //var textModel = SqlMapper.QueryFirstOrDefault<int>(DapperConnection, sql, param, commandType: CommandType.Text);

            var count = ExecuteScalar(GetSonuConnection(), sql);
            return count;
        }

        public int GetPendingCountcb1(string username)
        {
            var param = new DynamicParameters();
            string sql = "SELECT count(*) FROM MON_RESUMES WHERE flag1=2 and AssingedTo='" + username + "'";
            //var textModel = SqlMapper.QueryFirstOrDefault<int>(DapperConnection, sql, param, commandType: CommandType.Text);

            var count = ExecuteScalar(GetSonuConnection(), sql);
            return count;
        }


        public int GetUploadCountcitizen(string username)
        {
            var param = new DynamicParameters();
            string sql = "SELECT count(*) FROM EXTERNAL_RESUMES3 WHERE IsIndian is not null and  UPLOADBY='" + username + "'";
            //var textModel = SqlMapper.QueryFirstOrDefault<int>(DapperConnection, sql, param, commandType: CommandType.Text);

            var count = ExecuteScalar(GetSonuConnection(), sql);
            return count;
        }

        public int GetPendingCountcitizen(string username)
        {
            var param = new DynamicParameters();
            string sql = "SELECT count(*) FROM EXTERNAL_RESUMES3 WHERE IsIndian is null and  UPLOADBY='" + username + "'";
            //var textModel = SqlMapper.QueryFirstOrDefault<int>(DapperConnection, sql, param, commandType: CommandType.Text);

            var count = ExecuteScalar(GetSonuConnection(), sql);
            return count;
        }


        public int GetPendingCountcb(string username)
        {
            var param = new DynamicParameters();
            string sql = "SELECT count(*) FROM MON_RESUMES WHERE flag1=2 and  UPLOADBY='" + username + "'";
            //var textModel = SqlMapper.QueryFirstOrDefault<int>(DapperConnection, sql, param, commandType: CommandType.Text);

            var count = ExecuteScalar(GetSonuConnection(), sql);
            return count;
        }


        public int UpdateResume(ResumeUploadDetail resumeUploadModel)
        {
            var param = new DynamicParameters();
            int IsIndian = 0;
            if (resumeUploadModel.CitizenID == "INDIAN")
            {
                IsIndian = 1;
            }
            else

            {
                IsIndian = 0;
            }


            string sql = "UPDATE EXTERNAL_RESUMES  set SKILLS ='" + resumeUploadModel.Skills + "',";
            sql = sql + "FULLNAME='" + resumeUploadModel.FullName + "',";
            sql = sql + "Stateid='" + resumeUploadModel.Stateid + "',";
            sql = sql + "jobtitle='" + resumeUploadModel.JobTitle + "',";
            sql = sql + "CITY='" + resumeUploadModel.City + "',";
            sql = sql + "ContactNumber='" + resumeUploadModel.Phone + "',";
            sql = sql + "UPLOADBY='" + resumeUploadModel.UpdatedBy + "',";
            sql = sql + "zip='" + resumeUploadModel.ZIP + "',  flag1="+resumeUploadModel.Flag1+",";
            sql = sql + "JobCategory='" + resumeUploadModel.JobCategory + "',";
            sql = sql + "IsIndian=" + IsIndian + "";
            sql = sql + "uploaddate=" + DateTime.Today + "";
            sql = sql + "  WHERE EMAILID='" + resumeUploadModel.EmailID + "' and sno=" + resumeUploadModel.Sno;
             ExecuteNonQuery(GetSonuConnection(), sql);
            return 1;

        }

        public int UpdateResumeCbResumes(ResumeUploadDetail resumeUploadModel)
        {
            int IsIndian = 0;
            if (resumeUploadModel.CitizenID == "INDIAN")
            {
                IsIndian = 1;
            }
            else
               
            {
                IsIndian = 0;
            }


                var param = new DynamicParameters();
            string sql = "UPDATE MON_RESUMES  set SKILLS ='" + resumeUploadModel.Skills + "',";
            sql = sql + "FULLNAME='" + resumeUploadModel.FullName + "',";
            sql = sql + "Stateid='" + resumeUploadModel.Stateid + "',";
            sql = sql + "jobtitle='" + resumeUploadModel.JobTitle + "',";
            sql = sql + "CITY='" + resumeUploadModel.City + "',";
            sql = sql + "ContactNumber='" + resumeUploadModel.Phone + "',";
            sql = sql + "UPLOADBY='" + resumeUploadModel.UpdatedBy + "',";
            sql = sql + "uploadDate='" + DateTime.Today.Year+"-" +DateTime.Today.Month+"-"+DateTime.Today.Day+"',";
            sql = sql + "zip='" + resumeUploadModel.ZIP + "',  flag1=" + resumeUploadModel.Flag1 + ",";
            sql = sql + "JobCategory='" + resumeUploadModel.JobCategory + "',";
            sql = sql + "IsIndian=" + IsIndian + "";

            sql = sql + "  WHERE EMAILID='" + resumeUploadModel.EmailID + "' and sno=" + resumeUploadModel.Sno;
            ExecuteNonQuery(GetSonuConnection(), sql);
            return 1;

        }

        public int UpdateCitizen(CitizenUploadDetail resumeUploadModel)
        {
            int IsIndian = 0;
            if (resumeUploadModel.CitizenID == "INDIAN")
            {
                IsIndian = 1;
            }
            else

            {
                IsIndian = 0;
            }


            var param = new DynamicParameters();
            string sql = "UPDATE EXTERNAL_RESUMES3  set ";
          
            sql = sql + "IsIndian=" + IsIndian + "";

            sql = sql + "where sno=" + resumeUploadModel.Sno;
            ExecuteNonQuery(GetSonuConnection(), sql);
            return 1;

        }



        public void ExecuteNonQuery(string constring, string commandText, CommandType commandType, params SqlParameter[] commandParameters)
        {
            using (var connection = new SqlConnection(constring))
            using (var command = new SqlCommand(commandText, connection))
            {
                command.CommandType = commandType;
                command.Parameters.AddRange(commandParameters);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        public void ExecuteNonQuery(string constring, string commandText)
        {
            try
            {
                using (var connection = new SqlConnection(constring))
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.CommandType = CommandType.Text;
                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();
                }
            }
            catch (Exception ex)
            {

            }
        }

        public int ExecuteScalar(string constring, string commandText)
        {
            var count1 = "0";
            try
            {
                using (var connection = new SqlConnection(constring))
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.CommandType = CommandType.Text;
                    connection.Open();
                   count1=command.ExecuteScalar().ToString();
                    connection.Close();
                }
                return Convert.ToInt32(count1);
            }
            catch (Exception ex)
            {

            }
            return 0;
        }


        public DataSet GetLaetstUpdateRecords(string constring,string sql)
        {
             using (var connection = new SqlConnection(constring))

            using (var command = new SqlCommand(sql, connection))
            {
                DataSet ds = new DataSet();
                command.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(ds);
                connection.Close();
                return ds;
            }
        }
        public DataSet Getreport( string sql)
        {
            using (var connection = new SqlConnection(GetSonuConnection()))

            using (var command = new SqlCommand(sql, connection))
            {
                DataSet ds = new DataSet();
                command.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(ds);
                connection.Close();
                return ds;
            }
        }

        public void SendEmail(string email,string fullname, string jobskills, string keywords, string location, int ordertype = 0)
        {
            try
            {
                if (keywords == null)
                    keywords = "";
                if (location == null)
                    location = "All";
                DataSet ds = new DataSet("SearchJobs");
                var constr = GetSonuConnection();
                using (SqlConnection conn = new SqlConnection(constr))
                {
                    conn.Open();
                    SqlCommand sqlComm = new SqlCommand("SendJobAlertsITJC_Upload", conn);
                    sqlComm.Parameters.AddWithValue("@Email", email);
                    sqlComm.Parameters.AddWithValue("@FullName", fullname);
                    sqlComm.Parameters.AddWithValue("@JobSkills", jobskills);
                    sqlComm.Parameters.AddWithValue("@State", location);
                    sqlComm.Parameters.AddWithValue("@Location", ordertype);
                    sqlComm.Parameters.AddWithValue("@Source", ordertype);
                    sqlComm.CommandType = CommandType.StoredProcedure;
                    sqlComm.ExecuteNonQuery();
                    conn.Close();
                }
                
            }
            catch (Exception ex)
            {
                var me = ex.Message;

            }
           
        }
        public DataSet ExecuteStoredProcedure(string constring, string commandText, string sql)
        {
            using (var connection = new SqlConnection(constring))

            using (var command = new SqlCommand(sql, connection))
            {
                DataSet ds = new DataSet();
                command.CommandType = CommandType.Text;
                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(ds);
                connection.Close();
                return ds;
            }
        }


        public string GetSkillSet(string description, string title)
        {
            var constr = GetSonuConnection();

            using (var conn = new SqlConnection(constr))
            {
                conn.Open();

                using (var command = new SqlCommand("select dbo.GetSkillSet(@desc,@title)", conn))
                {


                    command.CommandType = CommandType.Text;
                    command.Parameters.Add(new SqlParameter("@desc", description));
                    command.Parameters.Add(new SqlParameter("@title", title));
                    int result = command.ExecuteNonQuery();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            return reader[0].ToString();

                        }
                    }
                    return "";

                }
                conn.Close();

            }

        }



        public DataSet ExecuteQuery(string constring, string commandText, params SqlParameter[] parameters)
        {
            using (var connection = new SqlConnection(constring))
            using (var command = new SqlCommand(commandText, connection))
            {
                DataSet ds = new DataSet();
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddRange(parameters);
                SqlDataAdapter da = new SqlDataAdapter(command);
                da.Fill(ds);
                connection.Close();
                return ds;
            }
        }

        public void executeJobSeekerAlert(string jobId, string jobTitle, string companyname, string jobskills, string State, string location, int source)
        {

            try
            {
                using (SqlConnection con = new SqlConnection(GetItjcConnection()))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SendJobAlertstoExtendedDB_Latest_KK", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@Job_ID", SqlDbType.VarChar).Value = jobId;
                        cmd.Parameters.Add("@JObTitle", SqlDbType.VarChar).Value = jobTitle;
                        cmd.Parameters.Add("@CompanyName", SqlDbType.VarChar).Value = companyname;
                        cmd.Parameters.Add("@JobSkills", SqlDbType.VarChar).Value = jobskills;
                        cmd.Parameters.Add("@State", SqlDbType.VarChar).Value = State;
                        cmd.Parameters.Add("@Location", SqlDbType.VarChar).Value = location;
                        cmd.Parameters.Add("@Source", SqlDbType.Int).Value = source;

                        cmd.ExecuteNonQuery();
                        con.Close();

                    }
                }

            }
            catch (Exception ex)
            {
                var x = ex.Message;
            }
        }


    }


    public class DapperConnection11
    {

        public IDbConnection DapperConnection
        {
            get
            {
                return new SqlConnection(ConfigurationManager.ConnectionStrings["ALERT_SERVER"].ToString());

            }
        }
    }
}