using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8
{
    internal abstract class Shape
    {
        public double Dim01 { get; set; }
        public double Dim02 { get; set; }
        public double Radius { get; set; }
        public abstract double GetArea();
        public void Display()
        {
            Console.WriteLine("This is a shape");
        }
    }
    class Rectangle:Shape
    {
        public override double GetArea()
        {
            return Dim01 * Dim02;
        }

    }
    class Circle:Shape
    {
        public override double GetArea()
        {
            return Math.PI*Math.Pow(Radius,2) ;
        }
    }
    interface IShape
    {
        double GetArea();
        void Display();
    }

    class RectangleInterface : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public RectangleInterface(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public double GetArea()
        {
            return Width * Height;
        }

        public void Display()
        {
            Console.WriteLine("This is a shape (interface).");
        }
    }

    class CircleInterface : IShape
    {
        public double Radius { get; set; }

        public CircleInterface(double radius)
        {
            Radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public void Display()
        {
            Console.WriteLine("This is a shape (interface).");
        }
    }

}
