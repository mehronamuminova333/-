using System;

namespace Фигуры
{
    class Program
    {
        static void Main(string[] args)
        {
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