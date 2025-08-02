using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LambdaDemo
{
    internal class EmploySort
    {
        static void Main()
        {
            List<Employ> employlist = new List<Employ>
            {
                new Employ { Empno = 10, Name = "pavan", Basic = 56874 },
                new Employ { Empno = 6, Name = "vamshi", Basic = 46236 },
                new Employ { Empno = 75, Name = "rock", Basic = 45620 },
                new Employ { Empno = 23, Name = "jenny", Basic = 9850 },
                new Employ { Empno = 1, Name = "prashanth", Basic = 74562 },

            };
            employlist.Sort();
            Console.WriteLine("sorted Data is :");
            var res1=employlist.Select(x => x);
            foreach(var x in res1) Console.WriteLine(x);
        }
    }
}
