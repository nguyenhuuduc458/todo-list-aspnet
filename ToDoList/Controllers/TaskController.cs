using System;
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
                if (Session["role"].Equals("2"))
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
                }
                else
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

        [HttpPost]
        public ActionResult updateScopeOfTask(string taskId, bool scope)
        {
            if (Session["userId"] != null)
            {
                _service.updateScopeOfTask(Int32.Parse(taskId), scope);
                _service.writeTaskLogWhenTaskStatusChange(Int32.Parse(taskId), Convert.ToString(Session["role"]), Convert.ToString(Session["userId"]), scope);
                string message = scope ? "Đã cập nhật trạng thái thành public " : "Đã cập nhật trạng thái thành private";
                return Json(new { Message = message });
            }
            return RedirectToAction("Index", "Account");
        }

        public ActionResult Detail(int? id) // id : taskId
        {
            if (Session["username"] == null || id == null)
            {
                return RedirectToAction("Index", "Account");
            }
            DetailTaskVM vm = _service.loadTaskDetail(id);
            if (vm == null)
            {
                return RedirectToAction("Index", "Task");
            }
            return View(vm);
        }

        //post comment and reload page
        [HttpPost]
        public ActionResult postComment(int taskId, string content)
        {
            Comment comment = new Comment();
            comment.Content = content;
            comment.EmployeeId = Int32.Parse(Session["userId"].ToString());
            comment.TaskId = taskId;
            comment.C_TimeStamp = DateTime.Now;
            _service.addComment(comment);
            DetailTaskVM vm = _service.loadTaskDetail(taskId);
            return PartialView("_CommentPartial", vm);
        }
    }
}