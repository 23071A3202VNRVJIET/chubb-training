using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{

        abstract class Shape
        {
            public abstract double CalculateArea();
            public abstract double CalculatePerimeter();
        }

        class Rectangle : Shape
        {
            public double Length { get; set; }
            public double Width { get; set; }

            public Rectangle(double length, double width)
            {
                Length = length;
                Width = width;
            }

            public override double CalculateArea() => Length * Width;
            public override double CalculatePerimeter() => 2 * (Length + Width);
        }

        class Circle : Shape
        {
            public double Radius { get; set; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public override double CalculateArea() => Math.PI * Radius * Radius;
            public override double CalculatePerimeter() => 2 * Math.PI * Radius;
        }

        class Square : Shape
        {
            public double Side { get; set; }

            public Square(double side)
            {
                Side = side;
            }

            public override double CalculateArea() => Side * Side;
            public override double CalculatePerimeter() => 4 * Side;
        }
    }
