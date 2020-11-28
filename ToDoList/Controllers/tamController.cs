using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ToDoList.Controllers
{
    public class tamController : Controller
    {
        // GET: tam
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult CreateT()
        {
            return View();
        }
    }
}