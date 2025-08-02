using oop_4.Abstraction;
using oop_4.Operator_Oveloading;
using oop_4.Partial;
using oop_4.Static;

namespace oop_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //4.Abtraction :  
            ////abstract :C# keyword [class-methods-properties]
            ////abstract class 
            ////abstract method 
            ////abstract property 


            //////2D Shape

            ////Shape shape = new Shape();
            //////Note :Cant't create Object of Abstract Class
            ////shape.GetArea();
            //Rectangle rectangle = new Rectangle() { Dim01=10,Dim02=5};
            //Console.WriteLine(rectangle.Perimeter);
            //Console.WriteLine(rectangle.GetArea);
            //rectangle.print();


            //Interface vs Abstract Class
            //.Net 3.1Core
            //------------------------------------------------------------------------------//
            // Operator Overloading
            //+,-,*,/,%,++,--,>,<,<,==,!=,>=,<=,||,&&,!,^,<<,>>

            //   //+

            //   // Complex Number : Real + Img
            //   // 4+3i
            //   //4+3ت
            //  Complex C01= new Complex() { Real=3,Imag=4};
            //  Complex C02= new Complex() { Real=4,Imag=2};
            //   //Console.WriteLine(C01);
            ////   //Console.WriteLine(C02);
            ////   //Complex C03= C01 + C02;
            ////   //Console.WriteLine(C03);

            ////   //++ --
            ////   //Unary Operator
            ////Complex C03=   C01++;
            ////   Console.WriteLine(C03);





            //   if(C01>C02)
            //   { Console.WriteLine("C01 greater than C02"); }
            //   else  
            //   { Console.WriteLine("C01 less than C02"); }



            //-----------------------------------------------------------------------------------//
            //double x = 12;
            //int y = (int)x;
            ////(int) : Casting Operator
            //Complex C01 = new Complex() { Real = 3, Imag = 4 };
            //string s = (string)C01;

            ////(string) :Convert Complex Number to String
            ////operator overloading
            //user-defined casting operator

            //--------------------------------------------------------------------------------------------------//
            //static :c# keyword [class-method -property - Constrctor -Attributes]
            //static class 
            //static method
            //static property 
            //static constructor 
            //static attributes 
            //Utilities U01 = new Utilities();
            //Utilities U02 = new Utilities();
            //Utilities U03 = new Utilities();
            //Console.WriteLine(U01.CmToInch(254));
            //Console.WriteLine(U02.CmToInch(254));
            //Console.WriteLine(U03.CmToInch(254));

            //Console.WriteLine(Utilities.CmToInch(254));
            //Console.WriteLine(Utilities.CmToInch(254));
            //Console.WriteLine(Utilities.CmToInch(254));


            //---------------------------------------------------------------------//
            //sealed : C# keyword [class-methods-properties]
            //-----------------------------------------------------------------//
            //partial class : C# keyword 
            //Employee employee = new Employee();
            //employee.Name = "Ahmed";
            //employee.ID = 1;
        }
    }
}
