using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models.IdentityManagement
{
    public class SecurityCheckModel
    {
        public bool IsTokenValid {get;set;}
        public string UserID { get; set; }
    }
}