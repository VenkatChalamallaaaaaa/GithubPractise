using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ItjobCafeApp.Models
{
    public  class StatesClass
    {
        public  List<SelectListItem> GetStates()
        {
            List<SelectListItem> Statelist = new List<SelectListItem>();
            Statelist.Add(new SelectListItem() { Value = "", Text = "Select State" });

            Statelist.Add(new SelectListItem() { Value = "AL", Text = "Alabama"});
            Statelist.Add(new SelectListItem() { Value = "AK", Text = "Alaska"});
            Statelist.Add(new SelectListItem() { Value = "AZ", Text = "Arizona"});
            Statelist.Add(new SelectListItem() { Value = "AR", Text = "Arkansas"});
            Statelist.Add(new SelectListItem() { Value = "CA", Text = "California"});
            Statelist.Add(new SelectListItem() { Value = "CO", Text = "Colorado"});
            Statelist.Add(new SelectListItem() { Value = "CT", Text = "Connecticut"});
            Statelist.Add(new SelectListItem() { Value = "DE", Text = "Delaware"});
            Statelist.Add(new SelectListItem() { Value = "DC", Text = "District of Columbia"});
            Statelist.Add(new SelectListItem() { Value = "FL", Text = "Florida"});
            Statelist.Add(new SelectListItem() { Value = "GA", Text = "Georgia"});
            Statelist.Add(new SelectListItem() { Value = "HI", Text = "Hawaii"});
            Statelist.Add(new SelectListItem() { Value = "ID", Text = "Idaho"});
            Statelist.Add(new SelectListItem() { Value = "IL", Text = "Illinois"});
            Statelist.Add(new SelectListItem() { Value = "IN", Text = "Indiana"});
            Statelist.Add(new SelectListItem() { Value = "IA", Text = "Iowa"});
            Statelist.Add(new SelectListItem() { Value = "KS", Text = "Kansas"});
            Statelist.Add(new SelectListItem() { Value = "KY", Text = "Kentucky"});
            Statelist.Add(new SelectListItem() { Value = "LA", Text = "Louisiana"});
            Statelist.Add(new SelectListItem() { Value = "ME", Text = "Maine"});
            Statelist.Add(new SelectListItem() { Value = "MD", Text = "Maryland"});
            Statelist.Add(new SelectListItem() { Value = "MA", Text = "Massachusetts"});
            Statelist.Add(new SelectListItem() { Value = "MI", Text = "Michigan"});
            Statelist.Add(new SelectListItem() { Value = "MN", Text = "Minnesota"});
            Statelist.Add(new SelectListItem() { Value = "MS", Text = "Mississippi"});
            Statelist.Add(new SelectListItem() { Value = "MO", Text = "Missouri"});
            Statelist.Add(new SelectListItem() { Value = "MT", Text = "Montana"});
            Statelist.Add(new SelectListItem() { Value = "NE", Text = "Nebraska"});
            Statelist.Add(new SelectListItem() { Value = "NV", Text = "Nevada"});
            Statelist.Add(new SelectListItem() { Value = "NH", Text = "New Hampshire"});
            Statelist.Add(new SelectListItem() { Value = "NJ", Text = "New Jersey"});
            Statelist.Add(new SelectListItem() { Value = "NM", Text = "New Mexico"});
            Statelist.Add(new SelectListItem() { Value = "NY", Text = "New York"});
            Statelist.Add(new SelectListItem() { Value = "NC", Text = "North Carolina"});
            Statelist.Add(new SelectListItem() { Value = "ND", Text = "North Dakota"});
            Statelist.Add(new SelectListItem() { Value = "OH", Text = "Ohio"});
            Statelist.Add(new SelectListItem() { Value = "OK", Text = "Oklahoma"});
            Statelist.Add(new SelectListItem() { Value = "OR", Text = "Oregon"});
            Statelist.Add(new SelectListItem() { Value = "PA", Text = "Pennsylvania"});
            Statelist.Add(new SelectListItem() { Value = "RI", Text = "Rhode Island"});
            Statelist.Add(new SelectListItem() { Value = "SC", Text = "South Carolina"});
            Statelist.Add(new SelectListItem() { Value = "SD", Text = "South Dakota"});
            Statelist.Add(new SelectListItem() { Value = "TN", Text = "Tennessee"});
            Statelist.Add(new SelectListItem() { Value = "TX", Text = "Texas"});
            Statelist.Add(new SelectListItem() { Value = "UT", Text = "Utah"});
            Statelist.Add(new SelectListItem() { Value = "VT", Text = "Vermont"});
            Statelist.Add(new SelectListItem() { Value = "VA", Text = "Virginia"});
            Statelist.Add(new SelectListItem() { Value = "WA", Text = "Washington"});
            Statelist.Add(new SelectListItem() { Value = "WV", Text = "West Virginia"});
            Statelist.Add(new SelectListItem() { Value = "WI", Text = "Wisconsin"});
            Statelist.Add(new SelectListItem() { Value = "WY", Text = "Wyoming"});
            return Statelist;
        }

        public  List<AdminUsers> GetUsers()
        {
            List<AdminUsers> users = new List<AdminUsers>();
            users.Add(new AdminUsers() { UserName = "KARUNAKAR", Password = "Soft@123", Role="Admin" });
            users.Add(new AdminUsers() { UserName = "DILSHAD", Password = "Soft@123", Role = "Admin" });
            users.Add(new AdminUsers() { UserName = "Bharathi", Password = "Bharathi@123", Role = "User" });
            users.Add(new AdminUsers() { UserName = "Seshu", Password = "Seshu@123", Role = "User" });
            users.Add(new AdminUsers() { UserName = "Rajini", Password = "Rajini@123", Role = "User" });
            users.Add(new AdminUsers() { UserName = "Laxman", Password = "Laxman@123", Role = "User" });
           
            return users;

        }
        

    }

    public class AdminUsers
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }
}