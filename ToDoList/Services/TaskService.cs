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
        private TaskStatusRepository taskStatusRepository;
        public TaskService()
        {
            taskRepository = new TaskRepository();
            assignmentRepository = new AssignmentRepository();
            taskStatusRepository = new TaskStatusRepository();
        }

        public TaskIndexVM getAllTaskOfUser(string filter, int pageIndex, int userId)
        {
            if (!isExistsTaskOfUser(userId)) return new TaskIndexVM();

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
            foreach(Assignment assignment in assignments )
            {
                if(assignment.EmployeeId == userId) {
                    return true;
                }
            }
            return false;
         }

        public IEnumerable<Task> filterTaskByTitle(IEnumerable<Task> tasks, String title)
        {
            List<Task> results = new List<Task>();
            foreach(Task task in tasks)
            {
                if(task.Title.Contains(title))
                {
                    results.Add(task);
                }
            }
            return results.ToList();
        }

        public void updateScopeOfTask(int taskId, bool scope)
        {
            Task task = taskRepository.GetById(taskId);
            task.Scope = scope;
            taskRepository.complete();
        }

        public TaskCreateVM getTaskCreateVM()
        {
            TaskCreateVM vm = new ViewModel.TaskCreateVM();
            vm.taskStatus = taskStatusRepository.GetAll().ToList();
            return vm;
        }

        //===================TEST - HIỂN
        public List<TaskStatu> GetAll()
        {
            return taskStatusRepository.GetAll().ToList();
        }

        public void Add(Task task)
        {
            taskRepository.Add(task);
        }
    }
}