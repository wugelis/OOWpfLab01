using Domain.AccountLab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.AccountLab
{
    public interface IEmployeeRepository
    {
        /// <summary>
        /// 取得所有員工資料
        /// </summary>
        /// <returns>員工資料清單</returns>
        IEnumerable<IEmployee> GetAllEmployees();
    }
}
