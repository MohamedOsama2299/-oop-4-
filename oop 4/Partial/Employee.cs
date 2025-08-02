using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_4.Partial
{
    internal partial class Employee
    {
        public int ID { get; set; }
    }
    partial class Employee
    {
        public string Name { get; set; }
    }

}
