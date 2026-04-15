using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CapaAsilo.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Donaciones()
        {
            return View();
        }

        public ActionResult Pagos()
        {
            return View();
        }

    }
}