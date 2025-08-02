using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_4.Abstraction
{
    internal class Rectangle : Shape  //Implement And Inherit from Shape
    {
     

        public override double GetArea()
        {
            return Dim01 * Dim02; 
        }
        public override double Perimeter
        {
            get
            {
                return 2 * (Dim01 + Dim02);
            }
        }

    }
}
