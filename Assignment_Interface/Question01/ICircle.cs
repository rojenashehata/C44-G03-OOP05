using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question01
{
    public interface ICircle:IShape
    {
        public double Radius { get; set; }
    }
}
