using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Dapper;
using System.Data;

namespace ItjobCafeApi.FeedsData.Infrastracture
{
    public interface IConnectionFactory
    {
        IDbConnection GetConnection { get; }       
    }

    public interface ILogConnectonFactory
    {
        IDbConnection GetConnection { get; }
    }

    public interface IItjobCafeConnectonFactory
    {
        IDbConnection GetConnection { get; }
    }
    public interface IJobs4allConnectionFactory
    {
        IDbConnection GetConnection { get; }
    }
    public interface IAlertServerConnectionFactory
    {
        IDbConnection GetConnection { get; }
    }

    public interface IGodaddyTserverConnectionString
    {
        IDbConnection GetConnection { get; }
    }

}