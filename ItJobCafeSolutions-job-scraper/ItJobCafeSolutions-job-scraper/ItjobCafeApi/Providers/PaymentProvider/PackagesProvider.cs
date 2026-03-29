using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ItjobCafeApi.Models;
using ItjobCafeApi.Models.IdentityManagement;
using ItjobCafeApi.FeedsData.Repositories.PaymentRepository;
using ItjobCafeApi.Providers.PaymentProvider;
using ItjobCafeApi.Models.PaymentManagement;

namespace ItjobCafeApi.Providers.PaymentProvider
{
    public class PackagesProvider :IPackagesProvider 
    {
        private IPackagesRepository _repo;

        public PackagesProvider(IPackagesRepository repo)
        {
            _repo = repo;
        }

        //public List<PackagesModel>GetJobPostingPackages(string Type)
        //{
          

        //    return _repo.GetJobPostingPackages(Type).Result.ToList<PackagesModel>();

        //}


    }
}