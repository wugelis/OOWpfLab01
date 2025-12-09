using DataAccess.Employees;
using DataAccess.Employees.Context;
using Domain.AccountLab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.AccountLab
{
    public class AccountLabSerAppServices
    {
        private readonly IEmployeeRepository _employeeRepository;

        public AccountLabSerAppServices(/* IEmployeeRepository employeeRepository */)
        {
            _employeeRepository = new EmployeeRepository(); //employeeRepository;
        }
        public IEnumerable<IEmployee> GetAllEmployees()
        {
            var employees = _employeeRepository.GetAllEmployees();

            return employees;
        }
    }
}
