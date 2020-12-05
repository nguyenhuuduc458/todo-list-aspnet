using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;
using ToDoList.Models;
using ToDoList.Repositories;
using ToDoList.ViewModel;

namespace ToDoList.Services
{
    public class TaskService
    {
        int pageSize = 3;
        private TaskRepository taskRepository;
        private AssignmentRepository assignmentRepository;
        private CommentRepository commentRepository;
        private TaskLogRepsitory taskLogRepository;
        private TaskStatusRepository taskStatusRepository;
        private EmployeeRepository employeeRepository;
        private FileManagerRepository fileManagerRepository;
        public TaskService()
        {
            taskRepository = new TaskRepository();
            assignmentRepository = new AssignmentRepository();
            commentRepository = new CommentRepository();
            taskLogRepository = new TaskLogRepsitory();
            taskStatusRepository = new TaskStatusRepository();
            employeeRepository = new EmployeeRepository();
            fileManagerRepository = new FileManagerRepository();
        }

        public TaskIndexVM getAllTaskOfUser(string filter, int pageIndex, int userId)
        {
            if (!isExistsTaskOfUser(userId)) return null;

            var tasks = taskRepository.getTaskOfUser(userId);

            if (!String.IsNullOrEmpty(filter))
            {
                tasks = filterTaskByTitle(tasks, filter);
            }

            return new TaskIndexVM
            {
                Tasks = PaginatedList<Task>.Create(tasks.ToList(), pageIndex, pageSize)
            };

        }

        public TaskIndexVM getAllTask(String filter, int pageIndex)
        {
            Expression<Func<Task, bool>> predicate = m => true;

            if (!String.IsNullOrEmpty(filter))
            {
                predicate = m => m.Title.ToLower().Contains(filter.ToLower());
            }
            var tasks = taskRepository.Find(predicate);
            return new TaskIndexVM
            {
                Tasks = PaginatedList<Task>.Create(tasks.OrderByDescending(m => m.StartDate).ToList(), pageIndex, pageSize)
            };
        }

        public bool isExistsTaskOfUser(int userId)
        {
            var assignments = assignmentRepository.GetAll();
            foreach (Assignment assignment in assignments)
            {
                if (assignment.EmployeeId == userId)
                {
                    return true;
                }
            }
            return false;
        }

        public IEnumerable<Task> filterTaskByTitle(IEnumerable<Task> tasks, String title)
        {
            List<Task> results = new List<Task>();
            foreach (Task task in tasks)
            {
                if (task.Title.Contains(title))
                {
                    results.Add(task);
                }
            }
            return results.ToList();
        }

        public void updateScopeOfTask(int taskId, bool scope)
        {
            //update status of task
            Task task = taskRepository.GetById(taskId);
            task.Scope = scope;
            taskRepository.complete();
        }

        // everytime when load task, run this function to auto update task status when it expired
        private void autoUpdateTaskStatusWhenExpired(List<Task> tasks)
        {
            foreach(Task task in tasks )
            {
                if(DateTime.Compare(task.EndDate, DateTime.Now) > 0 && task.StatusId == 1 )
                {
                    task.StatusId = 2;
                    taskRepository.complete();
                }
            }
        }

        
        public void writeTaskLogWhenTaskScopeChange(int taskId, string role, string userId, bool scope)
        {
            var taskLogContent = "";
            TaskLog taskLog = new TaskLog();
            
            if(role.Equals("1"))
            {
                taskLogContent = "Quản trị viên đã cập nhật phạm vi công việc thành " +  Convert.ToString(scope ? "public" : "private");
            }
            else if (role.Equals("2"))
            {
                taskLogContent = "Nhân viên đã cập nhật phạm vi công việc thành " + Convert.ToString(scope ? "public" : "private");
            } else
            {
                taskLogContent = "Ban điều hành đã cập nhật phạm vi công việc thành " + Convert.ToString(scope ? "public" : "private");
            }

            taskLog.TaskId = taskId;
            taskLog.EmployeeId = Int32.Parse(userId);
            taskLog.Content = taskLogContent;
            taskLog.C_TimeStamp = DateTime.Now;
            taskLogRepository.Add(taskLog);
            taskLogRepository.complete();
        }

        /*HANDLE IN PAGE TASK DETAIL*/
        public DetailTaskVM loadTaskDetail(int? taskId)
        {
            // get task detail
            Task task = taskRepository.GetById(taskId.GetValueOrDefault());
            if (task == null) return null;
            return new DetailTaskVM
            {
                task = task,
                Comments = taskRepository.loadCommentOfTask(taskId.GetValueOrDefault()),
                TaskLogs = taskRepository.loadTaskLogOfTask(taskId.GetValueOrDefault()),
                EmployeeAssign = taskRepository.getEmployeeAssignToTask(taskId.GetValueOrDefault()),
                Files = taskRepository.loadFileOfTask(taskId.GetValueOrDefault())
            };
        }


        public void addComment(Comment comment)
        {
            if (comment == null) return;
            commentRepository.Add(comment);
            commentRepository.complete();
        }

        public void AddAssignment(Assignment a)
        {
            assignmentRepository.Add(a);
        }

        public List<Employee> GetEmployeeByTaskId(int? id)
        {
            return assignmentRepository.GetEmployeeByTaskId(id.GetValueOrDefault());
        }

        public TaskCreateVM getTaskCreateVM(int? id)
        {
            TaskCreateVM vm = new TaskCreateVM();

            Task t = taskRepository.GetById(id.GetValueOrDefault());

            vm.EndDate = t.EndDate;
            vm.StartDate = t.StartDate;
            vm.Scope = t.Scope;
            vm.StatusId = t.StatusId;
            vm.Title = t.Title;

            return vm;
        }

        private bool isTaskTitleChange(int taskId, string newTitle)
        {
            string oldTitle = taskRepository.GetById(taskId).Title;
            if (oldTitle.Equals(newTitle))
                return false;
            return true;
        }

        public string writeTaskLogWhenTitleChange(int taskId,int role,int userId, string title)
        {
            if(isTaskTitleChange(taskId,title))
            {
                string oldTitle = taskRepository.GetById(taskId).Title;
                if (role == 1)
                {
                    string result = "+ Quản trị viên sửa tiêu đề công việc từ " + "'" + oldTitle  + "' thành '" + title + "'" + '\n' ;
                    return result;
                }
                else
                {
                    string result = "+ Nhân viên sửa tiêu đề công việc từ " + "'" + oldTitle + "' thành '" + title + "'\n";
                    return result;
                }

            }
            return null;
        }

        private bool isTaskStartDateChange(int taskId, DateTime newDate)
        {
            DateTime oldDate = taskRepository.GetById(taskId).StartDate;
            if (DateTime.Compare(oldDate,newDate) == 0)
                return false;
            return true;
        }

        public string writeTaskLogWhenStartDateChange(int taskId, int role, int userId, DateTime date)
        {
            if (isTaskStartDateChange(taskId, date))
            {
                DateTime oldDate = taskRepository.GetById(taskId).StartDate;
                if (role == 1)
                {
                    string result = "+ Quản trị viên sửa ngày bắt đầu công việc từ " + "'" + oldDate  + "' thành '" + date + "'\n";
                    return result;
                }
                else
                {
                    string result = "+ Nhân viên sửa ngày bắt đầu công việc từ " + "'" + oldDate + "' thành '" + date + "'\n";
                    return result;
                }

            }
            return null;
        }

        private bool isTaskEndDateChange(int taskId, DateTime newDate)
        {
            DateTime oldDate = taskRepository.GetById(taskId).EndDate;
            if (DateTime.Compare(oldDate,newDate) == 0)
                return false;
            return true;
        }

        public string writeTaskLogWhenEndDateChange(int taskId, int role, int userId, DateTime date)
        {
            if (isTaskEndDateChange(taskId, date))
            {
                DateTime oldDate = taskRepository.GetById(taskId).EndDate;
                if (role == 1)
                {
                    string result = "+ Quản trị viên sửa ngày kết thúc công việc từ " + "'" + oldDate + "' thành '" + date + "'\n";
                    return result;
                }
                else
                {
                    string result = "+ Nhân viên sửa ngày kết thúc công việc từ " + "'" + oldDate + "' thành '" + date + "'\n";
                    return result;
                }

            }
            return null;
        }

        private bool isTaskStatusChange(int taskId, int newStatusId)
        {
            int oldStatusId = taskRepository.GetById(taskId).StatusId;
            if (oldStatusId == newStatusId)
                return false;
            return true;
        }

        public string writeTaskLogWhenStatusChange(int taskId, int role, int userId, int statusId)
        {
            if (isTaskStatusChange(taskId, statusId))
            {
                string oldStatus = taskStatusRepository.GetById(taskRepository.GetById(taskId).StatusId).StatusName;
                string newStatus = taskStatusRepository.GetById(statusId).StatusName;
                if (role == 1)
                {
                    string result = "+ Quản trị viên sửa trạng thái công việc từ " + "'" + oldStatus + "' thành '" + newStatus + "'\n";
                    return result;
                }
                else
                {
                    string result = "+ Nhân viên sửa trạng thái công việc từ " + "'" + oldStatus + "' thành '" + newStatus + "'\n";
                    return result;
                }

            }
            return null;
        }

        private bool isTaskAssignChange(int taskId, List<int> newAssign, List<int> oldAssign)
        {
            if(newAssign.Count != oldAssign.Count )
            {
                return true;
            }
            else
            {
                foreach (int old in oldAssign)
                {
                    //note search contains
                    bool flag = true;
                    foreach (int newE in newAssign)
                    {
                        if (old == newE)
                        {
                            flag = false;
                            break;
                        }

                    }
                    if (flag == true)
                        return true;
                }
                return false;
            }
            
        }

        public string getStringEmployeeAssigned(List<int> assign)
        {
            string result = "";
            foreach(int item in assign)
            {
                result += employeeRepository.GetById(item).Name + ", ";
            }
            result = result.Remove(result.Length - 2);
            return result;
        }

        public string writeTaskLogAssignChange(int taskId, int role, int userId, List<int> assign)
        {
            List<int> oldAssign = ListEmployeeIdIsAssign(GetEmployeeByTaskId(taskId));
            if (isTaskAssignChange(taskId, assign,oldAssign))
            {
                if (role == 1)
                {
                    string result = "+ Quản trị viên sửa trạng thái công việc từ " + "'" + getStringEmployeeAssigned(oldAssign) + "' thành '" + getStringEmployeeAssigned(assign) + "'\n";
                    return result;
                }
                else
                {
                    string result = "+ Nhân viên sửa trạng thái công việc từ " + "'" + getStringEmployeeAssigned(oldAssign) + "' thành '" + getStringEmployeeAssigned(assign) + "'\n";
                    return result;
                }

            }
            return null;
        }

        public List<int> ListEmployeeIdIsAssign(List<Employee> list)
        {
            List<int> result = new List<int>();
            foreach (Employee e in list)
            {
                result.Add(e.Id);
            }
            return result;
        }

        public void AddTaskLog(TaskLog t)
        {
            taskLogRepository.Add(t);
        }

        public void Update(Task t)
        {
            taskRepository.Update(t);
        }


        public TaskStatu GetTaskStatuById(int id)
        {
            return taskStatusRepository.GetById(id);
        }

        public List<TaskStatu> GetAllTaskStatus()
        {
            return taskStatusRepository.GetAll().ToList();
        }

        public List<Employee> GetAllEmployee()
        {
            return employeeRepository.GetAll().ToList();
        }

        public void Add(Task task)
        {
            taskRepository.Add(task);
        }

        private List<Assignment> GetAssignByTaskId(int id)
        {
            return assignmentRepository.GetAssignByTaskId(id);
        }

        public void RemoveAssignByTaskId(int id)
        {
            List<Assignment> list = GetAssignByTaskId(id);
            assignmentRepository.RemoveRange(list);
        }

        public void AddFileManager(FileManager f)
        {
            fileManagerRepository.Add(f);
        }

        public List<FileManager> GetAllFileManager()
        {
            return fileManagerRepository.GetAll().ToList();
        }

        public bool isFileNameDuplicate(string path)
        {
            List<FileManager> list = fileManagerRepository.GetAll().ToList();
                foreach(FileManager item in list)
                {
                    if (item.C_Path == path)
                    return true;
                }
            return false;
        }

        //public string createFileName(int n, List<FileManager> list, string fileName, string fileRename, string extention, string uploadPath, string path)
        //{
        //    if (isFileNameDuplicate(path))
        //    {
        //        fileRename = fileName + " (" + n.ToString() + ")";
        //        n++;
        //        path = uploadPath + fileRename + extention;
        //        path = createFileName(n, list, fileName, fileRename, extention, uploadPath, path);
        //    }
        //    return path;
        //}
        public string createFileName(int n, List<FileManager> list, string fileName, string fileRename, string extention)
        {
            if (isFileNameDuplicate(fileName))
            {
                fileRename = fileName + " (" + n.ToString() + ")" + extention;
                n++;
               
                fileName = createFileName(n, list, fileName, fileRename, extention);
            }
            return fileName;
        }
        //cái này tui trả ra cái path ko lẻ viết thêm 1 cái trả ra cái name
        // tại vì nó sẽ kiểm coi tên có chưa, nếu có rồi thì nó sẽ thêm tenfile (1), rồi lấy cái tên đó so tiếp nếu có rồi thì tên file (2) cứ vậy
        // vậy h lúc hiện lên nó hiện tam.txt tam(1).txt tam(n).txt hả uah như wwinfdow luôn
        // nếu mà hiển thi lên đang tính dùng thẻ <a href="/File/item.filepath" target="_blank"> là nó show ra trang mới lấy 


    }
}