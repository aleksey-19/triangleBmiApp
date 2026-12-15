using System;

namespace TriangleBmiApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Программа: периметр треугольника и ИМТ");

            double a = 3;
            double b = 4;
            double c = 5;

            double perimeter = CalculateTrianglePerimeter(a, b, c);
            Console.WriteLine($"Периметр треугольника со сторонами {a}, {b}, {c} = {perimeter}");
        }

        // Вычисляет периметр треугольника (сумма трёх сторон)
        static double CalculateTrianglePerimeter(double a, double b, double c)
        {
            return a + b + c;
        }
    }
}