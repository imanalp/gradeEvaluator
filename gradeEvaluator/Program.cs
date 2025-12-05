using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gradeEvaluator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Number Between 0 and 100: ");
            int number= Convert.ToInt32(Console.ReadLine());
            if (number < 60) { Console.WriteLine("Fail"); }
            else if (number >=60 && number <= 69) { Console.WriteLine("Below Average"); }
            else if (number >=70 && number <= 79) { Console.WriteLine("Average"); }
            else if (number >=80 && number <= 89) { Console.WriteLine("Good"); }
            else if (number >=90 && number <= 100) { Console.WriteLine("Excellent");}
            else { Console.WriteLine("out of range"); }
        }
    }
}
