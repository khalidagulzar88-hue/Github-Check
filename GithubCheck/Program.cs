using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GithubCheck
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1, number, sum;

            Console.Write("Enter first number: ");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second number: ");
            number = Convert.ToInt32(Console.ReadLine());

            sum = num1 + number;

            Console.WriteLine("Sum = " + sum);

            Console.ReadKey(); // keeps console open
        }
    }
}