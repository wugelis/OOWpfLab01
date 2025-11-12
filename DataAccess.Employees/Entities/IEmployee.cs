using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Employees.Entities
{
    public interface IEmployee
    {
        string GetHelloWorld();
        string EmployeeId { get; set; }
        string Title { get; set; }
    }
}
