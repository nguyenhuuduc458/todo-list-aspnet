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
    }
}