using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ToDoList.Models;

namespace ToDoList.Repositories
{
    public class AssignmentRepository : Repository<Assignment>
    {
        public AssignmentRepository() : base() { }
        public ToDoListEntities context
        {
            get { return Context as ToDoListEntities; }
        }
<<<<<<< HEAD
=======

        public List<Employee> GetEmployeeByTaskId(int id)
        {
            var result = from e in context.Employees
                         join a in context.Assignments
                         on e.Id equals a.EmployeeId
                         where a.TaskId == id
                         select e;
            return result.ToList();
        }

        public List<Assignment> GetAssignByTaskId(int id)
        {
            var result = from a in context.Assignments
                         where a.TaskId == id
                         select a;
            return result.ToList();
        }
>>>>>>> feature/create_edit_task
    }
}