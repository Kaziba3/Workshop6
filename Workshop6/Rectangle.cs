using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Workshop6
{
    public class Rectangle
    {
        double length;
        double breadth;

        public double Length { get => length; set => length = value; }
        public double Breadth { get => breadth; set => breadth = value; }

        public double GetArea() => length * breadth;

        public double GetPerimeter() => 2 * (length + breadth);

    }
}