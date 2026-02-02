using System;

namespace Sana06
{
    public class Circle : Shape
    {
        private double Radius;

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return Math.PI * Math.Pow(Radius, 2);
        }

        public override double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"Коло: Радіус = {Radius:F2}, Площа = {CalculateArea():F2}, Периметр = {CalculatePerimeter():F2}");
        }
    }
}