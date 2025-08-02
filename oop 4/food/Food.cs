using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_4.food
{
    internal class Food
    {
        public int Freshness { get; set; }
        public Food()
        {
            Freshness = 0;
        }
        public static Food operator ++(Food freshness )

        {
            if (freshness == null)
            {
                throw new ArgumentNullException(nameof(freshness), "Food cannot be null");
            }
            return new Food { Freshness = freshness.Freshness + 1 };
        }
        public void Print()
        {
            Console.WriteLine($"Freshness Level: {Freshness}");
        }
    }
}
