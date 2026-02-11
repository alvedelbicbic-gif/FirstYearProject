// See https://aka.ms/new-console-template for more information

using System;

namespace niqa
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 20;
            int b = 5;

            int sum = Add(a, b);
            int difference = Subtract(a, b);
            int product = Multiply(a, b);
            double quotient = Divide(a, b);

            Console.WriteLine($"{a} + {b} = {sum}");
            Console.WriteLine($"{a} - {b} = {difference}");
            Console.WriteLine($"{a} * {b} = {product}");
            Console.WriteLine($"{a} / {b} = {quotient}");

            Console.ReadKey();
        }

        static int Add(int x, int y)
        {
            return x + y;
        }

        static int Subtract(int x, int y)
        {
            return x - y;
        }

        static int Multiply(int x, int y)
        {
            return x * y;
        }

        static double Divide(int x, int y)
        {
            return (double)x / y;
        }
    }
}
