using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8
{
    internal abstract class GeometricShape
    {
        public double Dimension1 { get; set; }
        public double Dimension2 { get; set; }
        public GeometricShape(double d1, double d2)
        {
            Dimension1 = d1;
            Dimension2 = d2;
        }
        public abstract double CalculateArea();
        public abstract double Perimeter { get; }
    }
    class Triangle:GeometricShape
    {
        public Triangle(double baseLength, double height) : base(baseLength, height) { }

        public override double CalculateArea()
        {
            return 0.5 * Dimension1 * Dimension2;
        }

        public override double Perimeter
        {
            get
            {
                
                double hypotenuse = Math.Sqrt(Dimension1 * Dimension1 + Dimension2 * Dimension2);
                return Dimension1 + Dimension2 + hypotenuse;
            }
        }

    }
    class Rectangle2:GeometricShape
    {
        public Rectangle2(double length, double width) : base(length, width) { }

        public override double CalculateArea()
        {
            return Dimension1 * Dimension2;
        }

        public override double Perimeter
        {
            get
            {
                return 2 * (Dimension1 + Dimension2);
            }
        }
    }
}
