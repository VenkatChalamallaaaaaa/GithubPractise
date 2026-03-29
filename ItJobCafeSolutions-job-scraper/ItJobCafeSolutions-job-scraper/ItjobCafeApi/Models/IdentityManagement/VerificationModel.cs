using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models.IdentityManagement
{
    public class VerificationModel
    {
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Code { get; set; }
        public string BaseUserId { get; set; }

    }
}