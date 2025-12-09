//using DataAccess.Employees.Entities;
using Domain.AccountLab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Employees
{
    /// <summary>
    /// 員工資料存取介面，提供員工資料的 CRUD 操作
    /// </summary>
    public interface IEmployeeRepository
    {
        /// <summary>
        /// 取得所有員工資料
        /// </summary>
        /// <returns>員工資料清單</returns>
        IEnumerable<IEmployee> GetAllEmployees();
        
        /// <summary>
        /// 根據員工編號取得單一員工資料
        /// </summary>
        /// <param name="employeeId">員工編號</param>
        /// <returns>符合條件的員工物件，若找不到則返回 null</returns>
        IEmployee GetEmployeeByID(string employeeId);
        
        /// <summary>
        /// 新增員工資料
        /// </summary>
        /// <param name="employee">要新增的員工物件</param>
        /// <returns>新增成功返回 true，否則返回 false</returns>
        bool AddEmployee(IEmployee employee);
        
        //bool DeleteEmployee(IEmployee employee);
        
        /// <summary>
        /// 更新員工資料
        /// </summary>
        /// <param name="employee">要更新的員工物件</param>
        /// <returns>更新成功返回 true，否則返回 false</returns>
        bool UpdateEmployee(IEmployee employee);
    }
}
