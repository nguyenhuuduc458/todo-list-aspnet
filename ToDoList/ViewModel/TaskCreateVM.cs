using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ToDoList.Models;

namespace ToDoList.ViewModel
{
    public class TaskCreateVM : Task
    {
        public List<TaskStatu> taskStatus { get; set; }
    }
}