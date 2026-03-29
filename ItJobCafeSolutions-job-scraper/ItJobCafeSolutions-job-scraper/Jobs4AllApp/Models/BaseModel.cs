using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Jobs4AllApp.Models
{
    public class BaseModel
    {
       
        public DateTime CreatedDate { get; set; }
        [DisplayName("Created By")]
        public string CreatedBy { get; set; }
        [DisplayName("Modified Date")]
        public DateTime ModifiedDate { get; set; } = DateTime.Now;
        [DisplayName("Modified By")]
        public string ModifiedBy { get; set; }

        public string BaseUserId { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}