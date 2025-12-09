//using DataAccess.Employees.Entities;
using Domain.AccountLab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Employees.Context
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private IEmployee[] _employees;

        public EmployeeRepository()
        {
            _employees = new IEmployee[]
            {
                new Employee() { EmployeeId = "gelis", Title = "工程師", Password="zzzxxccvBBBN" },
                new Employee() { EmployeeId = "Elsa", Title = "TEST" },
                new Employee() { EmployeeId = "Mary", Title = "TEST" },
                new Boss() { EmployeeId = "Tina", Title = "我是老闆" },
            };
        }

        public bool AddEmployee(IEmployee employee)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IEmployee> GetAllEmployees()
        {
            //IBoss boss01 = new Boss(); //new Boss() { EmployeeId = "老闆01" };
            var result = from account in _employees
                             //where account.GetType() == typeof(Boss)
                         select account;

            return result;
        }

        public IEmployee GetEmployeeByID(string employeeId)
        {
            return _employees.FirstOrDefault(e => e.EmployeeId == employeeId);
        }

        public bool UpdateEmployee(IEmployee employee)
        {
            throw new NotImplementedException();
        }
    }
}
