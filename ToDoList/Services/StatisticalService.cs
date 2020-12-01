using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ToDoList.Models;
using ToDoList.Repositories;
using ToDoList.ViewModel;

namespace ToDoList.Services
{
    public class StatisticalService
    {
        private TaskRepository taskRepository;
        int pageSize = 3;
        public StatisticalService()
        {
            taskRepository = new TaskRepository();
        }

        public StatisticalIndexVM loadStatiscalTaskByStatus(DateTime startDate, DateTime endDate, int pageIndex, int statusId)
        {
            var statiscalCriteria = taskRepository.loadStatiscalTaskByStatus(startDate, endDate, statusId);
            return new StatisticalIndexVM
            {
                statisticalTasks = PaginatedList<StatiscalTaskByStatusModel>
                                        .Create(statiscalCriteria.ToList(), pageIndex, pageSize)
            };
        }
    }
}