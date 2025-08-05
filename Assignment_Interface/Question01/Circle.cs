using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question01
{
    public class Circle : ICircle
    {
        public double Area { get ; set; }
        public double Radius { get; set; }

        public Circle( double radius)
        {
            if (radius > 0)
            {
                Radius = radius;
                Area = Math.PI * radius * radius;
            }
            else Console.WriteLine("Invalid negative radius!");
        }
        public  void DisPlayShapeInfo()
        {
            Console.WriteLine("This is a Circle shape ('_')");
            Console.WriteLine($"\tCircle => Radius:{Radius} ");

            Console.WriteLine($"\tArea of Circle ={Area}");

        }
    }
}
