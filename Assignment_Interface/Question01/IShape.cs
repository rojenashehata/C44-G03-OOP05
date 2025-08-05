using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question01
{
    public interface IShape
    {
          double Area { get; set; }

        //static IShape()
        //{
        //    Console.WriteLine("Constructor Loading..................");
        //}
       
        public void DisPlayShapeInfo();
        
    }
}
