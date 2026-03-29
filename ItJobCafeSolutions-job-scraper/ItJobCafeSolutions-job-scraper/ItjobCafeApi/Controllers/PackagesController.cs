using ItjobCafeApi.Models;
using ItjobCafeApi.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ItjobCafeApi.Models.PaymentManagement;
using ItjobCafeApi.Providers.PaymentProvider;


namespace ItjobCafeApi.Controllers
{
    [RoutePrefix("api/Packages")]
    public class PackagesController : ApiController
    {
        private IPackagesProvider   _provider;
        public PackagesController(IPackagesProvider provider)
        {
            _provider = provider;
        }
        //[HttpGet]
        //[Route("GetPackages")]
        //public HttpResponseMessage GetPackages(string Type)
        //{ 

        //    try
        //    {
        //        var packages = _provider.GetJobPostingPackages(Type);
        //        if (packages != null)
        //        {
        //            if (packages.Count == 0)
        //            {
        //                return Request.CreateResponse<List<PackagesModel>>(HttpStatusCode.OK, new List<PackagesModel>());
        //            }
        //            else
        //            {
        //                return Request.CreateResponse<List<PackagesModel>>(HttpStatusCode.OK, packages);
        //            }
        //        }
        //        else
        //            return Request.CreateErrorResponse(HttpStatusCode.NotFound, "Records not found");
        //    }
        //    catch (Exception ex)
        //    {
        //        return Request.CreateErrorResponse(HttpStatusCode.NotFound, ex.Message);
        //    }
        //}
    }
}
