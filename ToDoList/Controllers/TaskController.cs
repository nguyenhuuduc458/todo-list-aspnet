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
        public ActionResult Index(string searchString, string currentFilter,string filterByTaskStatus, int pageIndex = 1)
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
                    List<TaskStatu> listTaskStatus = _service.GetAllTaskStatus();
                    //ViewBag.listTaskStatus = 
                    if(String.IsNullOrEmpty(filterByTaskStatus))
                    {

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


        public ActionResult PublicTask(string searchString, string currentFilter, string filterByTaskStatus, int pageIndex = 1)
        {
            if(Session["userId"] == null || Session["role"].ToString().Equals("1") || Session["role"].ToString().Equals("3"))
            {
                return RedirectToAction("Index", "Account");
            }

            if (searchString != null)
            {
                pageIndex = 1;
            }
            else
            {
                searchString = currentFilter;
            }
            ViewBag.currentFilter = searchString;
            TaskIndexVM vm = _service.getAllPublicTask(searchString, pageIndex);
            return View(vm);
        }

        [HttpPost]
        public void autoUpdateTask()
        {
            _service.autoUpdateTask();
        }

        public ActionResult Create()
        {
            if (Session["userId"] != null)
            {
                List<TaskStatu> taskStatus = _service.GetAllTaskStatus();
                List<Employee> employee = _service.GetAllEmployee();

                SelectList listEmployee = new SelectList(employee, "Id", "Name", 1);
                SelectList listStatus = new SelectList(taskStatus, "Id", "StatusName", 1);

                ViewBag.listEmployee = listEmployee;
                ViewBag.listStatus = listStatus;
                return View(new TaskCreateVM());

            }
            return RedirectToAction("Index", "Account");
        }

        [HttpPost]
        public ActionResult Create(TaskCreateVM TaskCreateVM)
        {
            if (Session["userId"] != null)
            {
                Task task = new Task();
                task.EndDate = TaskCreateVM.EndDate;
                task.StartDate = TaskCreateVM.StartDate;
                task.Scope = TaskCreateVM.Scope;
                task.Title = TaskCreateVM.Title;
                task.StatusId = TaskCreateVM.StatusId;

                _service.Add(task);

                foreach(int employeeId in TaskCreateVM.EmployeeIsAssigned)
                {
                    Assignment a = new Assignment();
                    a.EmployeeId = employeeId;
                    a.TaskId = task.Id;

                    _service.AddAssignment(a);
                }

                return RedirectToAction("Index", "Task");
            }
            return RedirectToAction("Index", "Account");
        }

        public ActionResult Edit(int id)
        {
            if (Session["userId"] == null || id == 0)
            {
                return RedirectToAction("Index", "Account");
            }
            else
            {
                int userId = Int32.Parse(Session["userId"].ToString());
                int role = Int32.Parse(Session["role"].ToString());
                if(role != 1)
                {
                    if (!_service.isUserAssignForTask(userId, id))
                    {
                        return RedirectToAction("PublicTask", "Task");
                    }
                }
                
                TaskCreateVM vm = _service.getTaskCreateVM(id);

                List<Employee> listEmployee = _service.GetAllEmployee();
                List<Employee> EmployeeIsAssigned = _service.GetEmployeeByTaskId(id);

                MultiSelectList MTEmployeeIsAssigned = new MultiSelectList(listEmployee, "Id", "Name", _service.ListEmployeeIdIsAssign(EmployeeIsAssigned) );
                ViewBag.MTEmployeeIsAssigned = MTEmployeeIsAssigned;

                ViewBag.Scope = vm.Scope;

                List<TaskStatu> taskStatus = _service.GetAllTaskStatus();
                SelectList listStatus = new SelectList(taskStatus, "Id", "StatusName");
                ViewBag.listStatus = listStatus;

                return View(vm);
            }
        }

        [HttpPost]
        public ActionResult Edit(TaskCreateVM TaskCreateVM)
        {
            if (Session["userId"] == null)
            {
                return RedirectToAction("Index", "Account");
            }
            else
            {
                Task t = new Task();
                t.Id = TaskCreateVM.Id;
                t.Scope = TaskCreateVM.Scope;
                t.StartDate = TaskCreateVM.StartDate;
                t.EndDate = TaskCreateVM.EndDate;
                t.StatusId = TaskCreateVM.StatusId;
                t.Title = TaskCreateVM.Title;

                

                

                //WriteLog

                string log = _service.writeTaskLogWhenTitleChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.Title);
                log += _service.writeTaskLogWhenStartDateChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.StartDate);
                log += _service.writeTaskLogWhenEndDateChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.EndDate);
                log += _service.writeTaskLogWhenStatusChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.StatusId);
                log += _service.writeTaskLogAssignChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(),TaskCreateVM.EmployeeIsAssigned);

                //_service.Add

                //Delete all assign have task id
                _service.RemoveAssignByTaskId(t.Id);

                foreach (int employeeId in TaskCreateVM.EmployeeIsAssigned)
                {
                    Assignment a = new Assignment();
                    a.EmployeeId = employeeId;
                    a.TaskId = t.Id;

                    _service.AddAssignment(a);
                }
                _service.Update(t);

                return RedirectToAction("Index", "Task");
            }
        }

        private int ParseSessionRoleToInt()
        {
            return Int32.Parse(Session["role"].ToString());
        }

        private int ParseSessionUserIdToInt()
        {
            return Int32.Parse(Session["userId"].ToString());
        }

        [HttpPost]
        public ActionResult updateScopeOfTask(string taskId, bool scope)
        {
            if (Session["userId"] != null)
            {
                _service.updateScopeOfTask(Int32.Parse(taskId), scope);
                _service.writeTaskLogWhenTaskScopeChange(Int32.Parse(taskId), Convert.ToString(Session["role"]), Convert.ToString(Session["userId"]), scope);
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

        public FileResult DownloadFile(string fileName)
        {
            string path = Server.MapPath(@"\File\") + fileName;
            byte[] fileBytes = System.IO.File.ReadAllBytes(path);
            return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, fileName);
        }
    }
}