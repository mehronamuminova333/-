using System;

namespace Фигуры
{
    class Program
    {
        static void Main(string[] args)
        {
            // Работа с кругом и шаром
            Console.WriteLine("=== Работа с кругом/шаром ===");
            Console.Write("Введите радиус: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            double circumference = 2 * Math.PI * radius;
            Console.WriteLine($"Длина окружности: {circumference:F2}");

            double circleArea = Math.PI * Math.Pow(radius, 2);
            Console.WriteLine($"Площадь круга: {circleArea:F2}");

            double sphereVolume = (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
            Console.WriteLine($"Объем шара: {sphereVolume:F2}");

            Console.WriteLine("\n=== Работа с прямоугольником ===");
            // Работа с прямоугольником
            Console.Write("Введите длину прямоугольника: ");
            double length = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите ширину прямоугольника: ");
            double width = Convert.ToDouble(Console.ReadLine());

            double perimeter = 2 * (length + width);
            Console.WriteLine($"Периметр прямоугольника: {perimeter:F2}");

            double rectangleArea = length * width;
            Console.WriteLine($"Площадь прямоугольника: {rectangleArea:F2}");
        }
    }
}