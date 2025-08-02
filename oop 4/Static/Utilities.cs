using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace oop_4.Static
{
    //Helper Class  
    internal static class Utilities
    {
        public int x { get; set; }
        public int y { get; set; }
        private static double pi;
        public static double CmToInch(double cm)
        {
            return cm/2.54;
        }


        public static double PI             
            {
            get { 
                return 3.14159;
            }
        }

    }
}
