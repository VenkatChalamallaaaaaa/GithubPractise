using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ItjobCafeApi.Models
{
    public class EmailTrackModel
    {
        public string Email { get; set; }
        public string Title { get; set; }
        public string JobId { get; set; }
        public DateTime TrackDate { get; set; }
        public string Ip { get; set; }
    }

   
}