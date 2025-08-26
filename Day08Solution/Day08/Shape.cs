using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Day08
{
    internal abstract class Shape
    {
        public virtual void Draw()
        {
            Console.WriteLine("Drawing Shape");
        }
        public abstract double CalculateArea();

    }
    class Rect:Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public override void Draw()
        {
            Console.WriteLine("Drawing Rectangle");
        }
        public Rect(double height,double width)
        {
            Height=height;
            Width=width;
        }
        public override double CalculateArea()
        {
            return Height*Width;
        }



    }

}
