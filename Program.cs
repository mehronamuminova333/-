using System;

namespace Фигуры
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите радиус: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            double circumference = 2 * Math.PI * radius;
            Console.WriteLine($"Длина окружности: {circumference:F2}");
            double circleArea = Math.PI * Math.Pow(radius, 2);
            Console.WriteLine($"Площадь круга: {circleArea:F2}");
            double sphereVolume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
            Console.WriteLine($"Объем шара: {sphereVolume:F2}");
        }
    }
}
