using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAccountLab01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Lab 01
            //Employee emp = new Employee() { EmployeeId = "gelis"};
            //Boss boss = new Boss() { EmployeeId = "老闆" };

            //IEmployee myEmp = boss;

            //Console.WriteLine(myEmp.GetHelloWorld());
            #endregion

            #region Lab 02
            //var result = from x in "ABCDEFGHIJK".ToArray()
            //             where x == 'C'
            //             select x;
            //var result = "ABCDEFGHIJK".ToArray()
            //             .Where(x => x == 'C')
            //             .Select(x => x);

            //foreach (var a in result)
            //{
            //    Console.WriteLine(a);
            //}
            #endregion

            //IEmployee[] employees = new IEmployee[]
            //{
            //    new Employee() { EmployeeId = "gelis" },
            //    new Employee() { EmployeeId = "Elsa" },
            //    new Employee() { EmployeeId = "Mary" },
            //    new Boss() { EmployeeId = "Tina" },
            //};

            //IBoss boss01 = new Boss(); //new Boss() { EmployeeId = "老闆01" };

            //Console.WriteLine(boss01.PayMoney());


            //var result = from account in employees
            //             where account.GetType() == typeof(Boss)
            //             select account;

            //foreach (var emp01 in result)
            //{
            //    if(emp01 is IBoss)
            //    {
            //        Console.WriteLine($"老闆付錢 $ {(emp01 as IBoss).PayMoney()}");
            //    }
                
            //}

            //Console.WriteLine($"員工有 {result.Count()} 位");
            Console.ReadLine();
        }
    }

    
    

    

    
    
}
