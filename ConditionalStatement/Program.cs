using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConditionalStatement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // if statement example
            Console.WriteLine("Enter The Value a:");
            long a = long.Parse(Console.ReadLine());
            Console.WriteLine("Enter The Value b:");
            long b = long.Parse(Console.ReadLine());
            if (a > b)
            {
                Console.WriteLine("a is greater than b");
            }if(b > a) {
                Console.WriteLine("b is greater than a");
            }
            Console.ReadLine();


            // if-else statement example
            Console.WriteLine("Enter The Value c:");
            long c= long.Parse(Console.ReadLine());
            if (c / 2 == 0)
            {
                Console.WriteLine("it is even");
            }
            else if(c / 2 != 0)
            {
                Console.WriteLine("it is odd");
            }

        }
    }
}
