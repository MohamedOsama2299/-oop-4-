using oop_4.food;

namespace oop_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Food Meat = new Food { Freshness = 5 };
           Meat = ++Meat;                        
            Meat.Print();
            Console.WriteLine(Meat.Freshness);

        }
    }
}
