using System;
using System.Collections.Generic;
using System.Web.Mvc;
using ToDoList.Models;
using ToDoList.Services;
using ToDoList.ViewModel;

namespace ToDoList.Controllers
{
    public class TaskController : Controller
    {
        private TaskService _service;
        public TaskController()
        {
            _service = new TaskService();
        }

        // GET: Task
        public ActionResult Index(string searchString, string currentFilter, int pageIndex = 1)
        {
         
            if (Session["userId"] != null)
            {
                if(Session["role"] == "2")
                {
                    int userId = Convert.ToInt32(Session["userId"]);
                    if (searchString != null)
                    {
                        pageIndex = 1;
                    }
                    else
                    {
                        searchString = currentFilter;
                    }
                    ViewBag.currentFilter = searchString;
                    TaskIndexVM vm = _service.getAllTaskOfUser(searchString, pageIndex, userId);
                    return View(vm);
                } else
                {
                    if (searchString != null)
                    {
                        pageIndex = 1;
                    }
                    else
                    {
                        searchString = currentFilter;
                    }
                    ViewBag.currentFilter = searchString;
                    TaskIndexVM vm = _service.getAllTask(searchString, pageIndex);
                    return View(vm);
                }
              
            }
            return RedirectToAction("Index", "Account");
        }

        public ActionResult Create()
        {
            if (Session["userId"] != null)
            {
                List<TaskStatu> taskStatus = _service.GetAll();

                SelectList listStatus = new SelectList(taskStatus, "Id", "StatusName", 1);

                ViewBag.listStatus = listStatus;
                return View(new Task());

            }
            return RedirectToAction("Index", "Account");
        }

        [HttpPost]
        public ActionResult Create(Task Task)
        {
            _service.Add(Task);
            return RedirectToAction("Index", "Task");
        }

        [HttpPost]
        public ActionResult updateScopeOfTask(string taskId, bool scope)
        {
            if(Session["userId"] != null)
            {
                _service.updateScopeOfTask(Int32.Parse(taskId), scope);
                string message = scope ? "Đã cập nhật trạng thái thành public " : "Đã cập nhật trạng thái thành private";
                return Json(new { Message = message });
            }
            return RedirectToAction("Index", "Account");
        }
    }
}