using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day08
{
    internal interface IShape
    {
        double Area { get; }
        void Draw();
        void PrintDetails()
        {
            Console.WriteLine("Details");
        }

    }
    class Rectangle:IShape
    {
        public double Height { get; set; }
        public double Width { get; set; }
        public Rectangle(double height,double width)
        {
            Height = height;
            Width = width;
        }
        public double Area { get { return Height*Width; } }
        public void Draw()
        {
            Console.WriteLine("Drawing REctangle");
        }
        
    }
    class Circle:IShape
    {
        public double R { get; set; }

        public Circle(double r)
        {
            R = r;

        }
        public double Area { get { return 3.14*R*R; } }
        public void Draw()
        {
            Console.WriteLine("Drawing Circle");
        }
    }
}
