using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question01
{
    public class Rectangle:IRectangle
    {
        public double Area { get; set; }
        public double Length { get; set; }
        public double Width { get; set; }
        public Rectangle(double length, double width)
        {
            if (length > 0 || width > 0)
            {
                Length = length;
                Width = width;
                Area = length * width;
            }
            
            else Console.WriteLine("Invalid negative length or width!");

        }
        public void DisPlayShapeInfo()
        {
            Console.WriteLine("This is a Rectangle shap |'_'|");
            Console.WriteLine($"\tRectangle => length:{Length}, width:{Width} ");
            Console.WriteLine($"\tArea of Rectangle ={Area}");

        }
    }
}
