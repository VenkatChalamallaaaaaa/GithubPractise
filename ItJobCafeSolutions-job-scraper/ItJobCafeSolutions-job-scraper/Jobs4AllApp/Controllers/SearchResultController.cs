using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Jobs4AllApp.Controllers
{
    public class SearchResultController : Controller
    {
        // GET: SearchResult
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult JobTrack(string jobId)
        {
            string url = "/Home/NewWindow";
            return JavaScript(string.Format("window.open('{0}', '_blank', 'left=100,top=100,width=500,height=500,toolbar=no,resizable=no,scrollable=yes');", url));
        }

    }
}