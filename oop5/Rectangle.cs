using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop5
{
    internal class Rectangle : IRectangle
    {
        public double width { get; set; }
        public double height { get; set; }

        public double area
        {
            get { return width * height; }
        }

        double IShape.area { get => area; set => throw new NotImplementedException(); }

        public Rectangle(double width, double height)
        {
           this.width = width;
           this.height = height;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle: Width = {width}, Height = {height}, Area = {area:F2}");
        }

        public void displayshapeinfo()
        {
            throw new NotImplementedException();
        }
    }
}
