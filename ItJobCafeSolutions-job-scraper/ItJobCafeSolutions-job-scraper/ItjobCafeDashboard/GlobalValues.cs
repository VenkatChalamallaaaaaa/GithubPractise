using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeDashboard
{
    public static class GlobalValues
    {
        #region Api Links
        public static string ApiJobboard { get { return @"/api/JobBoard"; } }
        public static string ApiJobsLog { get { return @"/api/JobsLog"; } }
        public static string ApiJobsDetail { get { return @"/api/Itjobs"; } }
        public static string ApiClickDetails { get { return @"/api/JobBoard/GetClicksInfo"; } }
        public static string ApiDailyReport { get { return @"/api/JobBoard/GetDailyReport"; } }
        public static string Apicpcdetails { get { return @"/api/JobBoard/GetcpcInfo"; } }

        public static string ApiGetRevenueSource{ get { return @"/api/JobBoard/GetRevenueSources"; } }
        public static string ApiGetTrafficSource { get { return @"/api/JobBoard/GetTrafficSource"; } }
        public static string ApiGetTrafficModels { get { return @"/api/JobBoard/GetTrafficModels"; } }
        public static string ApiGetPriceRanage { get { return @"/api/JobBoard/GetPriceRange"; } }

        public static string ApiLogAnalysis { get { return @"/api/JobBoard/GetLogStats"; } }

        public static string ApiLogCompanyAnalysis { get { return @"/api/JobBoard/GetCompanyClicksInfo"; } }

        public static string ApiAlertManagmenet { get { return @"/api/AlertManagement"; } }

        public static string ApiProfileSearch { get { return @"/api/ProfileSearch/GetResumes"; } }

        public static string ApiJobSearchGetStates { get { return @"/api/JobSearch/GetStates"; } }

        public static string ApiDownloadResume { get { return @"/api/ProfileSearch/DownloadResume"; } }

        #endregion
    }
}