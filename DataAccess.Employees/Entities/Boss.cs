using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Employees.Entities
{
    public class Boss : Employee, IBoss, IEmployee
    {
        public Boss() { }
        public override string GetHelloWorld()
        {
            return "我是老闆";
        }

        public decimal PayMoney()
        {
            return 1000000M;
        }
    }
}
