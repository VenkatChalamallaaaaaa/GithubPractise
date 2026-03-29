using ItjobCafeApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Helper
{
    public class GlobalValuesClass
    {
        public static List<SourceModel> GetSources()
        {
            List<SourceModel> list = new List<SourceModel>();
            list.Add(new SourceModel() { SourceId = 1, Source = "AppCast" });
            list.Add(new SourceModel() { SourceId = 2, Source = "Zip" });
            list.Add(new SourceModel() { SourceId = 3, Source = "Jobg8" });
            list.Add(new SourceModel() { SourceId = 4, Source = "Nuvvo" });
            list.Add(new SourceModel() { SourceId = 5, Source = "Adjuna" });
            list.Add(new SourceModel() { SourceId = 6, Source = "Adjuna Non-IT" });
            list.Add(new SourceModel() { SourceId = 7, Source = "RD" });
            list.Add(new SourceModel() { SourceId = 8, Source = "Job Target" });
            list.Add(new SourceModel() { SourceId = 9, Source = "Pandalogic_CPC" });
            list.Add(new SourceModel() { SourceId = 19, Source = "Pandalogic_CPA" });
            list.Add(new SourceModel() { SourceId = 10, Source = "ZIP-STD" });
            list.Add(new SourceModel() { SourceId = 11, Source = "LENSA1" });
            list.Add(new SourceModel() { SourceId = 12, Source = "LENSA2" });
            list.Add(new SourceModel() { SourceId = 13, Source = "LENSA3" });
            // list.Add(new SourceModel() { SourceId = 18, Source = "DICE" });
            list.Add(new SourceModel() { SourceId = 14, Source = "JobsG8 Non-IT" });
            list.Add(new SourceModel() { SourceId = 15, Source = "Job Goal" });
            list.Add(new SourceModel() { SourceId = 21, Source = "Resume Library" });

            list.Add(new SourceModel() { SourceId = 22, Source = "Way Up" });
            
            list.Add(new SourceModel() { SourceId = 23, Source = "JOVIO" });
            list.Add(new SourceModel() { SourceId = 24, Source = "JOVIO CPA" });
            list.Add(new SourceModel() { SourceId = 25, Source = "CV-LIB" });
            list.Add(new SourceModel() { SourceId = 26, Source = "Click Trader" });
            list.Add(new SourceModel() { SourceId = 27, Source = "CAREER BLISS" });
            list.Add(new SourceModel() { SourceId = 28, Source = "JuJu" });
            list.Add(new SourceModel() { SourceId = 30, Source = "AppCast CPC" });
            list.Add(new SourceModel() { SourceId = 31, Source = "Linkup Jobs" });
           
            list.Add(new SourceModel() { SourceId = 50, Source = "Indeed Jobs" });
            list.Add(new SourceModel() { SourceId = 51, Source = "Radancy" });
            list.Add(new SourceModel() { SourceId = 55, Source = "Zippia Jobs" });
          
            list.Add(new SourceModel() { SourceId = 60, Source = "JobWallet-F" });

            list.Add(new SourceModel() { SourceId = 29, Source = "Firebrick" });

            list.Add(new SourceModel() { SourceId = 33, Source = "WhatJobs" });
            list.Add(new SourceModel() { SourceId = 34, Source = "JobsGet" });
            list.Add(new SourceModel() { SourceId = 35, Source = "JobsGet-V2" });
            list.Add(new SourceModel() { SourceId = 36, Source = "College Recruiter" });
            list.Add(new SourceModel() { SourceId = 32, Source = "Nexxt" });
            list.Add(new SourceModel() { SourceId = 37, Source = "MyJob Helper" });

            list.Add(new SourceModel() { SourceId = 40, Source = "Top-Banana-IT" });
            list.Add(new SourceModel() { SourceId = 41, Source = "Top-Banana-NON-IT" });

            list.Add(new SourceModel() { SourceId = 70, Source = "Direct Scrape" });

            return list;
        }
    }

   
}