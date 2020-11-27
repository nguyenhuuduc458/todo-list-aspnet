using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ToDoList.Models;

namespace ToDoList.Repositories
{
    public class TaskRepository : Repository<Task>
    {
        public TaskRepository() : base() { }

        public ToDoListEntities context
        {
            get { return Context as ToDoListEntities; }
        }

        public IEnumerable<Task> getTaskOfUser(int userId)
        {
            var tasks = from a in context.Assignments
                        join t in context.Tasks
                        on a.TaskId equals t.Id
                        where a.EmployeeId == userId
                        select t;
                        
            return tasks;
        }
    }
}