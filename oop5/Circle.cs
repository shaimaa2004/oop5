using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop5
{
    class Circle : ICircle
    {
        public double radius { get; set; }

        public double area
        {
            get { return Math.PI * radius * radius; }
        }

        double IShape.area { get => area; set => throw new NotImplementedException(); }

        public Circle(double radius)
        {
            this.radius = radius;
        }

        public void displayshapeinfo()
        {
            Console.WriteLine($"Circle: Radius = {radius}, Area = {area:F2}");
        }
    }
}
