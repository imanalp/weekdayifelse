using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace roz_haye_hafteh
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Number Between 0 and 6: ");
            int number= Convert.ToInt32(Console.ReadLine());
            if (number == 0) { Console.WriteLine("monday"); }
            else if (number == 1) { Console.WriteLine("tuesday"); }
            else if (number == 2) { Console.WriteLine("wednesday"); }
            else if (number == 3) { Console.WriteLine("thursday"); }
            else if (number == 4) { Console.WriteLine("friday"); }
            else if (number == 5) { Console.WriteLine("saturday"); }
            else if (number == 6) { Console.WriteLine("sunday"); }
            else { Console.WriteLine("out of range"); }



        }
    }
}
