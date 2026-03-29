
using Jobs4AllApp.Models.Jobs;
using Jobs4AllApp.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using Mirabeau.MsSql.Library;
using System.Net.NetworkInformation;
using System.Data;

namespace Jobs4AllApp.Utilities
{
    public  class SqlHelper
    {
        public static JobDetail GetJobDetail(string JobId)
        {

            var sqlhelper = new MsSqlHelper();
            
               SqlParameter[] Parameters =  {
                new SqlParameter("@JobId", JobId)
            };

            
                var dataset = sqlhelper.ExecuteDataSet("Data source = 209.59.189.133\\ITJOBCAFESERVER, 1435; Initial Catalog = Feeds; User Id = itjobcafe; Pwd = Chand@789!; Connection Timeout = 240", "Data source = 209.59.189.133\\ITJOBCAFESERVER,1435; Initial Catalog = Feeds; User Id = itjobcafe; Pwd = Chand@789!; Connection Timeout = 240", "GetJobDetails", Parameters);


         
            if (dataset.Tables[0].Rows.Count > 0)
            {

                var job = new JobDetail();
                job.ID = dataset.Tables[0].Rows[0]["ID"].ToString();
                job.SourceID =dataset.Tables[0].Rows[0]["SourceID"].ToString();
                job.Title = dataset.Tables[0].Rows[0]["Title"].ToString();
                job.url = dataset.Tables[0].Rows[0]["url"].ToString();
                job.Job_reference = dataset.Tables[0].Rows[0]["Job_reference"].ToString();
                job.StatusID =Convert.ToInt16( dataset.Tables[0].Rows[0]["StatusID"]);
                return job;
            }
            return new JobDetail();
        }

        // Getting job full details for job display
        //public static JobMaster GetfullJobDetails(string JobId)
        //{
        //    var sqlObject = new Core.MSSQL.SqlHelper.SqlHelperService("Data source =209.59.189.133\\ITJOBCAFESERVER,1435; Initial Catalog = Feeds; User Id = itjobcafe; Pwd = Chand@789!; Connection Timeout = 240");

        //    SqlParameter[] Parameters =  {
        //        new SqlParameter("@JobId", JobId)
        //    };
        //    var job = new JobMaster();
        //    var resultSet = sqlObject.GetDataTableBySPWithParam("GetJobFullDetails", Parameters);
        //    if (resultSet.Rows.Count > 0)
        //    {


        //        job.ID = resultSet.Rows[0]["ID"].ToString();

        //        job.Title = resultSet.Rows[0]["Title"].ToString();
        //        job.Company = resultSet.Rows[0]["Company"].ToString();
        //        job.City = resultSet.Rows[0]["City"].ToString();
        //        job.State = resultSet.Rows[0]["State"].ToString();
        //        job.Description = resultSet.Rows[0]["Description"].ToString();
        //        // job.Zip = resultSet.Rows[0]["Zip"].ToString();
        //        job.Url = resultSet.Rows[0]["url"].ToString();
        //        job.Status = Convert.ToInt32(resultSet.Rows[0]["StatusID"]);


        //    }
        //    return job;
        //}


        public static string GetJobDetails(LogModel logModel)
        {
            try
            {
                //var sqlhelper = new MsSqlHelper();
                //SqlParameterCollection sp = null;
                //sp.Add(new SqlParameter("@ID", logModel.Id));
                //sp.Add(new SqlParameter("@Source", logModel.Source));
                //sp.Add(new SqlParameter("@Userid", logModel.userid));
                //sp.Add(new SqlParameter("@userAgent", ""));
                //sp.Add(new SqlParameter("@reffrer", ""));



                string connetionString = null;
                SqlConnection connection;
                SqlDataAdapter adapter;
                SqlCommand command = new SqlCommand();

                DataSet ds = new DataSet();

                int i = 0;

                connetionString = "Data source = 209.59.189.133\\ITJOBCAFESERVER, 1435; Initial Catalog = Feeds; User Id = itjobcafe; Pwd = Chand@789!; Connection Timeout = 240";
                connection = new SqlConnection(connetionString);

                connection.Open();
                command.Connection = connection;
                command.CommandType = CommandType.StoredProcedure;
                command.CommandText = "Sp_logger_j4";
                command.Parameters.Add(new SqlParameter("@ID", logModel.Id));
                command.Parameters.Add(new SqlParameter("@Ip", logModel.IpAddress));

                command.Parameters.Add(new SqlParameter("@Source", logModel.Source));

                command.Parameters.Add(new SqlParameter("@Userid", logModel.userid));
                command.Parameters.Add(new SqlParameter("@userAgent", logModel.userAgent));

                command.Parameters.Add(new SqlParameter("@reffrer", logModel.Ref));

                //param = new SqlParameter("@COUNTRY", "Germany");
                //param.Direction = ParameterDirection.Input;
                //param.DbType = DbType.String;
                //command.Parameters.Add(param);


                adapter = new SqlDataAdapter(command);
                adapter.Fill(ds);
                connection.Close();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    var valx = ds.Tables[0].Rows[0][0].ToString();
                    
                    return valx;
                }
                else
                {
                    return "https://jobs4all.us/jobsearch/jobs?q=NA&l=NA&utm_campaign=Job-EXP-ITJC&utm_medium=ITJCEXP&utm_source=Job-EXP-ITJC";

                }

            }
            catch (Exception ex)
            {
                AddtoLog(new LogModel()
                {
                    Id = logModel.Id,
                    IpAddress = logModel.IpAddress,
                    Source = logModel.Source + "-JNF",
                    Notes = ex.Message,
                    userAgent = "",
                    Ref = "Error"

                });
                return "https://jobs4all.us/jobsearch/jobs?q=NA&l=NA&utm_campaign=Job-EXP-j4aC&utm_medium=j4aexp&utm_source=J4a";

            }

        }

        public static DataTable GetData(string connectionString, string StoredProcedure, params SqlParameter[] commandParameters)
        {
            var sqlhelper = new MsSqlHelper();
            DataSet ds = sqlhelper.ExecuteDataSet(connectionString, CommandType.StoredProcedure, StoredProcedure, commandParameters);

            return ds.Tables[0];
        }


        public static void AddtoLog(LogModel logModel)
        {


            string connetionString = null;
            SqlConnection connection;
         
            SqlCommand command = new SqlCommand();

            DataSet ds = new DataSet();

            int i = 0;

            connetionString = "Data source = 209.59.189.133\\ITJOBCAFESERVER, 1435; Initial Catalog = Feeds; User Id = itjobcafe; Pwd = Chand@789!; Connection Timeout = 240";
            connection = new SqlConnection(connetionString);

            connection.Open();
            command.Connection = connection;
            command.CommandType = CommandType.Text;
                           var sql = "Insert into Tbl_jobviewLog(ID,IP,Source,notes) values( '" + logModel.Id + "','" + logModel.IpAddress + "','" + logModel.Source + "','" + logModel.Notes + "')";

            command.CommandText = sql;
            var resultSet = command.ExecuteNonQuery();
            connection.Close();

        }


    }
}