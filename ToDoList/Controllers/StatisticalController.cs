using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ToDoList.Services;
using ToDoList.ViewModel;

namespace ToDoList.Controllers
{
    public class StatisticalController : Controller
    {
        private StatisticalService _service;
        public StatisticalController()
        {
            _service = new StatisticalService();
        }
        // GET: Statistical
        public ActionResult Index()
        {
            if (Session["username"] == null || Session["role"].Equals("2"))
            {
                return RedirectToAction("Index", "Account");
            }
            return View();
        }

        [HttpGet]
        public ActionResult loadStatiscalTaskByStatus(DateTime startDate, DateTime endDate,  int statusId, int pageIndex = 1)
        {
            if (Session["username"] == null || Session["role"].Equals("2"))
            {
                return RedirectToAction("Index", "Account");
            }
            ViewBag.startDate = startDate;
            ViewBag.endDate = endDate;
            ViewBag.statusId = statusId;
            StatisticalIndexVM vm = _service.loadStatiscalTaskByStatus(startDate, endDate, pageIndex, statusId);
            return PartialView("StatisticalTaskByStatus", vm);
        }
    }


}