using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Jobs4AllApp.Models;

namespace Jobs4AllApp.Utilities
{
    public static class MasterDetails
    {
        public static List<SelectListItem> GetStates()
        {
            try
            {
                List<SelectListItem> stateList = new List<SelectListItem>();
                var models = new ApiClient().GetAsync(GlobalValues.ApiJobSearchGetStates);
                if (models != null)
                {
                    var StateModel = JsonConvert.DeserializeObject<List<StateModel>>(models.Data);
                    stateList.Add(new SelectListItem() { Value = "", Text = " Select State" });
                    foreach (var item in StateModel)
                    {
                        stateList.Add(new SelectListItem() { Value = item.Abbreviation, Text = item.Name });
                    }

                }

                return stateList;

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
            return new List<SelectListItem>();
        }


        public static List<SelectListItem> GetReasons()
        {
            try
            {
                List<SelectListItem> UnsubReasonList = new List<SelectListItem>();
                var models = new ApiClient().GetAsync(GlobalValues.ApiUnsubGetReasons);
                if (models != null)
                {
                    var UnSubModel = JsonConvert.DeserializeObject<List<UnSubReasonsModel>>(models.Data);
                    UnsubReasonList.Add(new SelectListItem() { Value = "", Text = " Select Reason" });
                    foreach (var item in UnSubModel)
                    {
                        UnsubReasonList.Add(new SelectListItem() { Value = item.Reasonid, Text = item.ReasonName });
                    }

                }

                return UnsubReasonList;

            }
            catch (Exception ex)
            {
                ErrorLog.LogError(ex.Message);
            }
            return new List<SelectListItem>();
        }





        public static List<SelectListItem> JobsCategories()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Value = "", Text = " Select Job type" });            
            list.Add(new SelectListItem() { Value = "Full Time", Text = "Full Time" });
            list.Add(new SelectListItem() { Value = "Part Time", Text = "Part Time" });          
            list.Add(new SelectListItem() { Value = "Contract" , Text="Contract"});
            list.Add(new SelectListItem() { Value = "Contract Hire", Text = "Contract Hire" });
          //  list.Add(new SelectListItem() { Value = "Remote", Text = "Remote" }); ;
            return list;
        }

        public static List<SelectListItem> PaymentType()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Value = "", Text = "Select Duration" });
            list.Add(new SelectListItem() { Value = "Yearly", Text = "Yearly" });
            list.Add(new SelectListItem() { Value = "Monthly", Text = "Monthly" });
            list.Add(new SelectListItem() { Value = "Hourly", Text = "Hourly" }); ;


            return list;
        }

        public static List<SelectListItem> WorkAuthorizationList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Value = "", Text = "Work Authorization" });
            list.Add(new SelectListItem() { Value = "Any", Text = "Any" });
            list.Add(new SelectListItem() { Value = "Citizen", Text = "Citizen" });
            list.Add(new SelectListItem() { Value = "GreenCard", Text = "Green Card" });
            list.Add(new SelectListItem() { Value = "EAD", Text = "EAD" });
            list.Add(new SelectListItem() { Value = "H1B", Text = "H1B" });
            list.Add(new SelectListItem() { Value = "TN Visa", Text = "TN Visa" });
            list.Add(new SelectListItem() { Value = "StudentVisa", Text = "Student Visa" });

            return list;
        }

        public static List<SelectListItem> DurationType()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Value = "", Text = "Select Duration" });
            list.Add(new SelectListItem() { Value = "Years", Text = "Years" });
            list.Add(new SelectListItem() { Value = "Months", Text = "Months" });
            list.Add(new SelectListItem() { Value = "Days", Text = "Days" }); 
            return list;
        }

        public static List<SelectListItem> EducationList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Value = "", Text = "Select Education" });
            list.Add(new SelectListItem() { Value = "Graduate", Text = "Graduate" });
            list.Add(new SelectListItem() { Value = "Under Graduate", Text = "Under Graduate" });
            list.Add(new SelectListItem() { Value = "High school", Text = "High school" });
            list.Add(new SelectListItem() { Value = "High School Diploma", Text = "High School Diploma" });
            return list;
        }

        public static List<SelectListItem> JobStatusList()
        {
            List<SelectListItem> list = new List<SelectListItem>();
            list.Add(new SelectListItem() { Value = "0", Text = "InActive" });
            list.Add(new SelectListItem() { Value = "1", Text = "Active" });
           
            return list;
        }


        public static List<SelectListItem> GetSelectListItems(List<SelectListItem> masterItem, string selectedItem = "", string DefaultSelection = "", bool NoDefault = false, bool Active = false)
        {
            List<SelectListItem> selectedlist = new List<SelectListItem>();
            var defaultSelect = string.IsNullOrEmpty(selectedItem) ? false : true;
            if (NoDefault == false)
            {
                if (!string.IsNullOrEmpty(DefaultSelection))
                {
                    selectedlist.Add(new SelectListItem() { Text = DefaultSelection, Value = "", Selected = defaultSelect });
                }
            }
            if (masterItem != null && masterItem.Count > 0)
            {

                foreach (var item in masterItem)
                {
                    if (selectedItem != null && item.Value!="")
                    {

                        if (selectedItem.Trim() == item.Value.ToString())
                        {
                            selectedlist.Add(new SelectListItem() { Text = item.Text, Value = item.Value.ToString(), Selected = true });
                        }
                        else
                        {
                            selectedlist.Add(new SelectListItem() { Text = item.Text, Value = item.Value.ToString(), Selected = false });
                        }
                    }
                }
            }
            return selectedlist;
        }

    }
}