using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace oop_4.Operator_Oveloading
{
    internal class Complex
    {
        public int Real { get; set; }
        public int Imag { get; set; }


        //operator overloading
        //+

        // Must be static and public
        public static Complex operator +(Complex Left, Complex Right)
        {
            return new Complex
            {
                Real = (Left?.Real ?? 0) + (Right?.Real ?? 0),
                Imag = (Left?.Imag ?? 0) + (Right?.Imag ?? 0)
            };
        }


        //operator overloading
        //++ --

        // Function : public -static
        public static Complex operator ++(Complex complex)
        {
            if (complex == null)
            {
                complex.Real++;
                return complex;
            }
            return new Complex();
        }



        //Comparsion Operator Binary :> < >= <= == != 
        //must be boolean
        public static bool operator >(Complex Left, Complex Right)
        {
            if (Left.Real == Right.Real)
                return Left.Real > Right.Real;
                    return Left.Imag > Right.Imag;
        }
        public static bool operator <(Complex Left, Complex Right)
        {
            if (Left.Real == Right.Real)
                return Left.Real <Right.Real;
                    return Left.Imag < Right.Imag;
        }


        //user-defined casting operator
        // Complex-->string
        //function : public -static

        public static explicit operator string(Complex complex)
        {
            return complex.ToString();

        }
        public static implicit operator int(Complex complex)
        {
            return complex.Real;
        }
        public override string ToString()
        {
            return $"{Real} + {Imag}i";
        }
       
    }
}
