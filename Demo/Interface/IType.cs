using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Interface
{
    internal interface IType
    {
        //signature for property
        //contract 
        //implement all what in interface
        public int Id { get; set; }

        public void print();
        public void printMessage() //not exist before c#8
        {
            Console.WriteLine();
        }
    }
}
