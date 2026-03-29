using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Jobs4AllApp.Models
{
    public class GoogleEventModel
    {
        public string Category { get; set; }
        public string Action { get; set; }
        public string Label { get; set; }
        public int Value { get; set; }
        public bool? NonInteraction { get; set; }
    }
}