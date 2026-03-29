using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.FeedsData.Infrastracture
{
    public class ConnectionFactory:IConnectionFactory
    {
       // private readonly string connectionString = ConfigurationManager.ConnectionStrings["ITJC_DBConnectionString"];
        private readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["ITJC_FeederConnectionString"];
        public IDbConnection GetConnection
        {
            get
            {
                var factory = DbProviderFactories.GetFactory("System.Data.SqlClient");
                var conn = factory.CreateConnection();
                conn.ConnectionString = connectionString;
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                return conn;
            }
        }      
    }

    public class logConnectionFactory : ILogConnectonFactory
    {
        // private readonly string connectionString = ConfigurationManager.ConnectionStrings["ITJC_DBConnectionString"];
        private readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["ITJC_LogConnectionString"];
        public IDbConnection GetConnection
        {
            get
            {
                var factory = DbProviderFactories.GetFactory("System.Data.SqlClient");
                var conn = factory.CreateConnection();
                conn.ConnectionString = connectionString;
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                return conn;
            }
        }
    }

    public class ItjobCafeConnectionFactory : IItjobCafeConnectonFactory
    {
        // private readonly string connectionString = ConfigurationManager.ConnectionStrings["ITJC_DBConnectionString"];
        private readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["ITJC_DBConnectionString"];
        public IDbConnection GetConnection
        {
            get
            {
                var factory = DbProviderFactories.GetFactory("System.Data.SqlClient");
                var conn = factory.CreateConnection();
                conn.ConnectionString = connectionString;
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                return conn;
            }
        }
    }

    public class Jobs4allConnectionFactory : IJobs4allConnectionFactory
    {
        // private readonly string connectionString = ConfigurationManager.ConnectionStrings["ITJC_DBConnectionString"];
        private readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["Jobs4AllConnectionString"];
        public IDbConnection GetConnection
        {
            get
            {
                var factory = DbProviderFactories.GetFactory("System.Data.SqlClient");
                var conn = factory.CreateConnection();
                conn.ConnectionString = connectionString;
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                return conn;
            }
        }
    }

    public class AlertServerConnectionFactory : IAlertServerConnectionFactory
    {
        // private readonly string connectionString = ConfigurationManager.ConnectionStrings["ITJC_DBConnectionString"];
        private readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["ALERT_SERVER"];
        public IDbConnection GetConnection
        {
            get
            {
                var factory = DbProviderFactories.GetFactory("System.Data.SqlClient");
                var conn = factory.CreateConnection();
                conn.ConnectionString = connectionString;
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                return conn;
            }
        }
    }


    public class GodaddyTserverConnectionString :IGodaddyTserverConnectionString
    {
        // private readonly string connectionString = ConfigurationManager.ConnectionStrings["ITJC_DBConnectionString"];
        private readonly string connectionString = System.Configuration.ConfigurationManager.AppSettings["GodaddyTserverConnectionString"];
        public IDbConnection GetConnection
        {
            get
            {
                var factory = DbProviderFactories.GetFactory("System.Data.SqlClient");
                var conn = factory.CreateConnection();
                conn.ConnectionString = connectionString;
                if (conn.State != ConnectionState.Open)
                {
                    conn.Open();
                }
                return conn;
            }
        }
    }




}