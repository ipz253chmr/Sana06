using System;

namespace Sana06
{
    public class Triangle : Shape
    {
        private double SideA;
        private double SideB;
        private double SideC;

        public Triangle(double sideA, double sideB, double sideC)
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public override double CalculateArea()
        {
            double p = CalculatePerimeter() / 2;
            return Math.Sqrt(p * (p - SideA) * (p - SideB) * (p - SideC));
        }

        public override double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"Трикутник: Сторони = {SideA}, {SideB}, {SideC}, Площа = {CalculateArea():F2}, Периметр = {CalculatePerimeter():F2}");
        }
    }
}