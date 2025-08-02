using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LambdaDemo
{
    internal class LambdaExample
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
            Console.WriteLine("Employ list is :");

            var res1 = employlist.Select(x => x);
            foreach(var i in res1)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("compared list is :");

            var res2 = employlist.Where(x => x.Name.StartsWith("p"));
            foreach(var v1 in res2)
            {
                Console.WriteLine(v1);
            }
            Console.WriteLine("Whose Basic is greater than 50000");
            var res3 = employlist.Where(x => x.Basic >= 50000);
            foreach(var v1 in res3)
            {
                Console.WriteLine(v1);
            }
        }
    }
}
