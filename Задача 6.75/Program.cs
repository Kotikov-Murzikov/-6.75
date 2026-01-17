
using System;
class Program
{
    static void Main()
    {
        //Console.Write("Введите n: ");
        //int n = int.Parse(Console.ReadLine());

        double a = 0, b = 1;
        double e = 0.001;
        double f(double x) => Math.Pow(x, 4) + 2 * Math.Pow(x, 3) - x - 1;
        int c = 0;
        while (b - a > e)
        {
            double i = (a + b) / 2;
            if (f(a) * f(a) < 0)
                b = i;
            else
                a = i;
            c++;
        }
        double r = (a + b) / 2;
        Console.WriteLine($"{r:F4}");
    }
}