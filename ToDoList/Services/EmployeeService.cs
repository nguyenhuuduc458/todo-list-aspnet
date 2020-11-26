using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;
using ToDoList.Models;
using ToDoList.Repositories;

namespace ToDoList.Services
{
    public class EmployeeService
    {

        private EmployeeRepository employeeRepository;

        public EmployeeService()
        {
            employeeRepository = new EmployeeRepository();    
        }

        public string GetMd5hash(MD5 md5hash, string input)
        {
            byte[] data = md5hash.ComputeHash(Encoding.UTF8.GetBytes(input));
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
            {
                sb.Append(data[i].ToString("X2"));
            }
            return sb.ToString();
        }

        public bool VerifyMd5Hash(MD5 md5hash, string input, string hash)
        {
            var hashOfInput = GetMd5hash(md5hash, input);
            if (String.Compare(hash, hashOfInput) == 0)
            {
                return true;
            }
            return false;
        }

        public Employee Login(string username, string password)
        {
            MD5 md5 = MD5.Create();
            var hashPassword = GetMd5hash(md5, password);

            Expression<Func<Employee, bool>> predicate = m => m.Email.Equals(username) && m.C_Password.Equals(hashPassword);
            Employee employee = employeeRepository.Find(predicate).FirstOrDefault();

            return employee == null ? null : employee;
        }

        public IEnumerable<Employee> getAllEmployee(string sortOrder, string filter)
        {
            Expression<Func<Employee, bool>> predicate = m => m.RoleId == 2;

            if(!String.IsNullOrEmpty(filter))
            {
                predicate = m => m.Name.ToLower().Contains(filter.ToLower());    
            }

            var employees = employeeRepository.Find(predicate);

            switch (sortOrder)
            {
                case "Name":
                    employees = employees.OrderByDescending(e => e.Name);
                    break;
                case "Birthdate":
                    employees = employees.OrderBy(e => e.BirthDate);
                    break;
                case "Birthdate_desc":
                    employees = employees.OrderByDescending(e => e.BirthDate);
                    break;
                default:
                    employees = employees.OrderBy(e => e.Email);
                    break;
            }
            return employees.ToList();

        }

        public void lockAndUnlockUser(int userId, bool status)
        {
            if (userId < 0 ) return;
            var employee = employeeRepository.GetById(userId);

            if (employee == null) return;
            employee.IsActive = status;
            employeeRepository.complete();
        } 

    }
}