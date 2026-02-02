using System;

namespace Sana06
{
    public class Rectangle : Shape
    {
        private double Width;
        private double Height;

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }

        public override void GetInfo()
        {
            Console.WriteLine($"Прямокутник: Ширина = {Width}, Висота = {Height}, Площа = {CalculateArea():F2}, Периметр = {CalculatePerimeter():F2}");
        }
    }
}