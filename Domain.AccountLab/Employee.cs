//using DataAccess.Employees.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Domain.AccountLab
{
    public class Employee : Account, IEmployee
    {
        protected string _employeeId;
        public string EmployeeId
        {
            get { return _employeeId; }
            set { _employeeId = value; }
        }
        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        protected string _title;
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }
        public Employee() { }

        public virtual string GetHelloWorld()
        {
            return $"Hello my name is {_employeeId} !!";
        }
    }
}
