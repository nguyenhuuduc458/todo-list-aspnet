using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ToDoList.Models;
using ToDoList.Services;

namespace ToDoList.Controllers
{
    public class EmployeeController : Controller
    {
        private EmployeeService _service;

        public EmployeeController()
        {
            _service = new EmployeeService();
        }

        public ActionResult Index(String sortOrder, String filter)
        {
            ViewBag.sortName = String.IsNullOrEmpty(sortOrder) ? "Name" : "";
            ViewBag.sortBirthDate = sortOrder == "Birthdate_desc" ? "Birthdate" : "Birthdate_desc";
            ViewBag.filterValue = filter;

            IEnumerable<Employee> employees = _service.getAllEmployee(sortOrder, filter);
            if(Session["username"] == null)
            {
                return RedirectToAction("Index", "Account");
            }
            return View(employees);
        }

        [HttpPost]
        public ActionResult lockAndUnlockUser(String userId, bool status)
        {
            _service.lockAndUnlockUser(Int32.Parse(userId), status);
            string message = !status ? "Đã khóa người dùng" : "Đã mở khóa người dùng";
            return Json(new { Message = message});
        }
    }
}