using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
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
        public TaskService()
        {
            taskRepository = new TaskRepository();
            assignmentRepository = new AssignmentRepository();
            commentRepository = new CommentRepository();
            taskLogRepository = new TaskLogRepsitory();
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
                Tasks = PaginatedList<Task>.Create(tasks.ToList(), pageIndex, pageSize)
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
    }
}