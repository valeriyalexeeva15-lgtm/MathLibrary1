using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathLibrary1;

namespace MathConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathTools math = new MathTools();

            int sum = math.Add(10, 5);
            int product = math.Multiply(3, 7);

            Console.WriteLine($"10 + 5 = {sum}");
            Console.WriteLine($"3 * 7 = {product}");

            Console.ReadKey();
        }
    }
}
