using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cshomework10
{
    class ComplexNumber
    {
        private double re;
        private double im;

        public ComplexNumber(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public override bool Equals(object obj)
        {
            ComplexNumber other = obj as ComplexNumber;
            if (other is null)
            {
                return false;
            }
            return re == other.re && im == other.im;
        }

        public override int GetHashCode()
        {
            return re.GetHashCode() ^ im.GetHashCode();
        }

        public override string ToString()
        {
            if (im < 0)
            {
                return re + " - " + (-im) + "i";
            }
            return re + " + " + im + "i";
        }

        public static bool operator ==(ComplexNumber a, ComplexNumber b)
        {
            if (a is null)
            {
                return b is null;
            }
            return a.Equals(b);
        }

        public static bool operator !=(ComplexNumber a, ComplexNumber b)
        {
            return !(a == b);
        }

        public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.re + b.re, a.im + b.im);
        }

        public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.re - b.re, a.im - b.im);
        }

        public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
        {
            return new ComplexNumber(a.re * b.re - a.im * b.im, a.re * b.im + a.im * b.re);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Домашнее задание 12.1. Комплексные числа (действий от пользователя не требуется).");

            ComplexNumber a = new ComplexNumber(2, 3);
            ComplexNumber b = new ComplexNumber(1, -4);

            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("a + b = " + (a + b));
            Console.WriteLine("a - b = " + (a - b));
            Console.WriteLine("a * b = " + (a * b));
            Console.WriteLine("a == b: " + (a == b));
            Console.WriteLine("a == (2 + 3i): " + (a == new ComplexNumber(2, 3)));
        }
    }

}
