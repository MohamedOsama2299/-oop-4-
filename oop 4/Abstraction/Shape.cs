    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_4.Abstraction
{

    // Abstract class :Partial Class [Not fully Implemnted Class] 
    //Concrete Class :Fully Implemented Class
    internal abstract class Shape
    {
        public double Dim01 { get; set; }
        public double Dim02 { get; set; }




        //Abstract method :Like virtual method witout  Implementation
        public abstract  double GetArea();

        // Make this method abstract


        // Abstract property  :Like virtual property witout  Implementation
        public abstract double Perimeter { get; }

        public void print()
        {
            Console.WriteLine("This is a shape");
        }

    }
}
