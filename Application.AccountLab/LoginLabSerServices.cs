using ApplicationService.AccountLab.ViewModels;
using DataAccess.Employees;
using Domain.AccountLab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.AccountLab
{
    public class LoginLabSerServices
    {
        private readonly IEmployeeRepository _employeeRepository;

        public LoginLabSerServices(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public bool Login(LoginVM login)
        {
            Employee employee = _employeeRepository
                .GetEmployeeByID(login.UserId) as Employee;

            if (login.UserId == employee.EmployeeId 
                && login.Password == GetDescryptedPassword(employee.Password))
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="encryptedPassword"></param>
        /// <returns></returns>
        string GetDescryptedPassword(string encryptedPassword)
        {
            string result = "abcde";
            if(encryptedPassword == "zzzxxccvBBBN")
            {
                return result;
            }

            return string.Empty;
        }
    }
}
