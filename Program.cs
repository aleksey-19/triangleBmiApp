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

            double weight = 70;
            double height = 1.75;

            double bmi = CalculateBMI(weight, height);
            Console.WriteLine($"ИМТ при весе {weight} кг и росте {height} м = {bmi:F2}");
        }

        /// <summary>
        /// Вычисляет периметр треугольника.
        /// </summary>
        /// <param name="a">Первая сторона</param>
        /// <param name="b">Вторая сторона</param>
        /// <param name="c">Третья сторона</param>
        /// <returns>Сумма трёх сторон</returns>
        static double CalculateTrianglePerimeter(double a, double b, double c)
        {
            return a + b + c;
        }

        /// <summary>
        /// Вычисляет индекс массы тела (ИМТ).
        /// </summary>
        /// <param name="weight">Вес в кг</param>
        /// <param name="height">Рост в метрах</param>
        /// <returns>ИМТ = вес / рост²</returns>
        static double CalculateBMI(double weight, double height)
        {
            return weight / (height * height);
        }
    }
}