using System;
using System.Text;

namespace Sana06
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Shape[] shapes = new Shape[]
            {
                new Circle(5.5),
                new Rectangle(10, 20),
                new Triangle(3, 4, 5),
                new Circle(10),
                new Rectangle(5, 5)
            };

            Console.WriteLine("Інформація про фігури\n");

            Shape maxAreaShape = shapes[0];

            foreach (var shape in shapes)
            {
                shape.GetInfo();
                if (shape.CalculateArea() > maxAreaShape.CalculateArea())
                {
                    maxAreaShape = shape;
                }
            }

            Console.WriteLine("\n--------------------------------");
            Console.WriteLine("Фігура з найбільшою площею:");
            maxAreaShape.GetInfo();
        }
    }
}