using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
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

        private void createViewBagForView()
        {
            List<TaskStatu> taskStatus = _service.GetAllTaskStatus();
            List<Employee> employee = _service.GetAllEmployee();

            SelectList listEmployee = new SelectList(employee, "Id", "Name", 0);
            SelectList listStatus = new SelectList(taskStatus, "Id", "StatusName", 1);
            ViewBag.listEmployee = listEmployee;
            ViewBag.listStatus = listStatus;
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

        public ActionResult Create()
        {
            if (Session["userId"] != null)
            {
                createViewBagForView();

                return View(new TaskCreateVM());

            }
            return RedirectToAction("Index", "Account");
        }

        private bool dateValid(DateTime start,DateTime end)
        {
            if (DateTime.Compare(start, end) < 0)
                return true;
            return false;
        }

        [HttpPost]
        public ActionResult Create(TaskCreateVM TaskCreateVM)
        {
            if (Session["userId"] != null)
            {
                bool flag = true;
                DateTime defaultDate = new DateTime(1,1,1);
                DateTime now = DateTime.Now;

                if(string.IsNullOrEmpty(TaskCreateVM.Title))
                {
                    ViewBag.errorTitle = "Vui lòng nhập tiêu đề";
                    flag = false;
                }
                if(DateTime.Compare(TaskCreateVM.StartDate,defaultDate) == 0)
                {
                    ViewBag.errorStartDate = "Vui lòng chọn thời điểm bắt đầu";
                    flag = false;
                }
                if (DateTime.Compare(TaskCreateVM.EndDate, defaultDate) == 0)
                {
                    ViewBag.errorEndDate = "Vui lòng chọn thời điểm kết thúc";
                    flag = false;
                }
                if(TaskCreateVM.StartDate != null && TaskCreateVM.EndDate != null)
                {
                    if (!dateValid(TaskCreateVM.StartDate, TaskCreateVM.EndDate))
                    {
                        ViewBag.ErrorEndDate = "Thời điểm bắt đầu không được lớn hơn kết thúc";
                        flag = false;
                    }
                }
                if( DateTime.Compare(now,TaskCreateVM.EndDate)  > 0 )
                {
                    ViewBag.errorEndDate = "Thời điểm kết thúc phải lớn hơn hiện tại";
                    flag = false;
                }
                if (TaskCreateVM.EmployeeIsAssigned == null && Session["role"].ToString().Equals("1"))
                {
                    ViewBag.ErrorEmployeeIsAssigned = "Vui lòng phân công";
                    flag = false;
                }

                if(flag == false)
                {
                    createViewBagForView();
                    return View(TaskCreateVM);
                }

                else if(ModelState.IsValid )
                {
                    //Add Task
                    Task task = new Task();
                    task.EndDate = TaskCreateVM.EndDate;
                    task.StartDate = TaskCreateVM.StartDate;
                    task.Scope = TaskCreateVM.Scope;
                    task.Title = TaskCreateVM.Title;
                    task.StatusId = TaskCreateVM.StatusId;

                    _service.Add(task);

                    if(Session["role"].ToString().Equals("1"))
                    {
                        foreach (int employeeId in TaskCreateVM.EmployeeIsAssigned)
                        {
                            Assignment a = new Assignment();
                            a.EmployeeId = employeeId;
                            a.TaskId = task.Id;

                            _service.AddAssignment(a);
                        }

                    }
                    else
                    {
                        Assignment a = new Assignment();
                        a.EmployeeId = ParseSessionUserIdToInt();
                        a.TaskId = task.Id;

                        _service.AddAssignment(a);
                    }

                    //upload file
                    if (TaskCreateVM.File != null)
                    {
                        //Use Namespace called :  System.IO  
                        string FileName = Path.GetFileNameWithoutExtension(TaskCreateVM.File.FileName).Trim();

                        //To Get File Extension  
                        string FileExtension = Path.GetExtension(TaskCreateVM.File.FileName);

                        //Add Current Date To Attached File Name  

                        //Get Upload path from Web.Config file AppSettings.  
                        string UploadPath = Server.MapPath(@"\File\");

                        //string path = UploadPath + FileName + FileExtension;
                        //Its Create complete path to store in server.  
                        //FileName += FileExtension;
                        if (_service.isFileNameDuplicate(FileName))
                        {
                            FileName = _service.createFileName(1, _service.GetAllFileManager(), FileName, "", FileExtension);
                        }

                        //Add to file manager
                        FileManager fileManager = new FileManager();
                        fileManager.C_Path = FileName;
                        fileManager.TaskId = task.Id;

                        _service.AddFileManager(fileManager);

                        //To copy and save file into server.  
                        TaskCreateVM.File.SaveAs(UploadPath + FileName);

                    }

                    //Write Log
                    TaskLog tl = new TaskLog();
                    tl.TaskId = task.Id;
                    tl.Content = "Đã khởi tạo công việc";
                    tl.C_TimeStamp = DateTime.Now;
                    tl.EmployeeId = ParseSessionUserIdToInt();
                    _service.AddTaskLog(tl);


                    return RedirectToAction("Index", "Task");
                }
                
            }
            return RedirectToAction("Index", "Account");
        }


        public ActionResult Edit(int? id)
        {
            if (Session["userId"] == null || id == null)
            {
                return RedirectToAction("Index", "Account");
            }
            else
            {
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
                bool flag = true;
                DateTime defaultDate = new DateTime(1, 1, 1);
                DateTime now = DateTime.Now;

                if (string.IsNullOrEmpty(TaskCreateVM.Title))
                {
                    ViewBag.errorTitle = "Vui lòng nhập tiêu đề";
                    flag = false;
                }
                if (DateTime.Compare(TaskCreateVM.StartDate, defaultDate) == 0)
                {
                    ViewBag.errorStartDate = "Vui lòng chọn thời điểm bắt đầu";
                    flag = false;
                }
                if (DateTime.Compare(TaskCreateVM.EndDate, defaultDate) == 0)
                {
                    ViewBag.errorEndDate = "Vui lòng chọn thời điểm kết thúc";
                    flag = false;
                }
                if (TaskCreateVM.StartDate != null && TaskCreateVM.EndDate != null)
                {
                    if (!dateValid(TaskCreateVM.StartDate, TaskCreateVM.EndDate))
                    {
                        ViewBag.ErrorEndDate = "Thời điểm bắt đầu không được lớn hơn kết thúc";
                        flag = false;
                    }
                }
                //if (DateTime.Compare(now, TaskCreateVM.EndDate) > 0)
                //{
                //    ViewBag.errorEndDate = "Thời điểm kết thúc phải lớn hơn hiện tại";
                //    flag = false; 
                //}
                if (TaskCreateVM.EmployeeIsAssigned == null)
                {
                    ViewBag.ErrorEmployeeIsAssigned = "Vui lòng phân công";
                    flag = false;
                }

                if (flag == false)
                {
                    TaskCreateVM vm = _service.getTaskCreateVM(TaskCreateVM.Id);

                    List<Employee> listEmployee = _service.GetAllEmployee();
                    List<Employee> EmployeeIsAssigned = _service.GetEmployeeByTaskId(TaskCreateVM.Id);

                    MultiSelectList MTEmployeeIsAssigned = new MultiSelectList(listEmployee, "Id", "Name", _service.ListEmployeeIdIsAssign(EmployeeIsAssigned));
                    ViewBag.MTEmployeeIsAssigned = MTEmployeeIsAssigned;

                    ViewBag.Scope = vm.Scope;

                    List<TaskStatu> taskStatus = _service.GetAllTaskStatus();
                    SelectList listStatus = new SelectList(taskStatus, "Id", "StatusName");
                    ViewBag.listStatus = listStatus;
                    return View(TaskCreateVM);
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
                    if (DateTime.Compare(now, t.EndDate) > 0)
                    {
                        t.StatusId = 3; //Trễ hạn
                    }

                    //WriteLog
                    string log = _service.writeTaskLogWhenTitleChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.Title);
                    log += _service.writeTaskLogWhenStartDateChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.StartDate);
                    log += _service.writeTaskLogWhenEndDateChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.EndDate);
                    log += _service.writeTaskLogWhenStatusChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), t.StatusId);
                    log += _service.writeTaskLogAssignChange(t.Id, ParseSessionRoleToInt(), ParseSessionUserIdToInt(), TaskCreateVM.EmployeeIsAssigned);

                    TaskLog tl = new TaskLog();
                    tl.Content = log;
                    tl.EmployeeId = ParseSessionUserIdToInt();
                    tl.C_TimeStamp = DateTime.Now;
                    tl.TaskId = t.Id;

                    //_service.Add Task Log
                    _service.AddTaskLog(tl);

                    //Delete all assign have task id
                    _service.RemoveAssignByTaskId(t.Id);
                    //Add new Assign
                    foreach (int employeeId in TaskCreateVM.EmployeeIsAssigned)
                    {
                        Assignment a = new Assignment();
                        a.EmployeeId = employeeId;
                        a.TaskId = t.Id;

                        _service.AddAssignment(a);
                    }

                    //add Task
                    _service.Update(t);

                    return RedirectToAction("Index", "Task");
                }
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
    }
}