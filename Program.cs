using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cshomework10
{
    class Rational
    {
        private int numerator;
        private int denominator;

        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Знаменатель не может быть равен нулю");
            }
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
            int g = Gcd(Math.Abs(numerator), denominator);
            this.numerator = numerator / g;
            this.denominator = denominator / g;
        }

        private static int Gcd(int a, int b)
        {
            while (b != 0)
            {
                int t = a % b;
                a = b;
                b = t;
            }
            return a;
        }

        public override bool Equals(object obj)
        {
            Rational other = obj as Rational;
            if (other is null)
            {
                return false;
            }
            return numerator == other.numerator && denominator == other.denominator;
        }

        public override int GetHashCode()
        {
            return numerator * 31 + denominator;
        }

        public override string ToString()
        {
            if (denominator == 1)
            {
                return numerator.ToString();
            }
            return numerator + "/" + denominator;
        }

        public static bool operator ==(Rational a, Rational b)
        {
            if (a is null)
            {
                return b is null;
            }
            return a.Equals(b);
        }

        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }

        public static bool operator <(Rational a, Rational b)
        {
            return a.numerator * b.denominator < b.numerator * a.denominator;
        }

        public static bool operator >(Rational a, Rational b)
        {
            return a.numerator * b.denominator > b.numerator * a.denominator;
        }

        public static bool operator <=(Rational a, Rational b)
        {
            return !(a > b);
        }

        public static bool operator >=(Rational a, Rational b)
        {
            return !(a < b);
        }

        public static Rational operator +(Rational a, Rational b)
        {
            return new Rational(a.numerator * b.denominator + b.numerator * a.denominator, a.denominator * b.denominator);
        }

        public static Rational operator -(Rational a, Rational b)
        {
            return new Rational(a.numerator * b.denominator - b.numerator * a.denominator, a.denominator * b.denominator);
        }

        public static Rational operator *(Rational a, Rational b)
        {
            return new Rational(a.numerator * b.numerator, a.denominator * b.denominator);
        }

        public static Rational operator /(Rational a, Rational b)
        {
            return new Rational(a.numerator * b.denominator, a.denominator * b.numerator);
        }

        public static Rational operator %(Rational a, Rational b)
        {
            Rational q = a / b;
            int whole = q.numerator / q.denominator;
            return a - new Rational(whole, 1) * b;
        }

        public static Rational operator ++(Rational r)
        {
            return new Rational(r.numerator + r.denominator, r.denominator);
        }

        public static Rational operator --(Rational r)
        {
            return new Rational(r.numerator - r.denominator, r.denominator);
        }

        public static implicit operator Rational(int n)
        {
            return new Rational(n, 1);
        }

        public static explicit operator int(Rational r)
        {
            return r.numerator / r.denominator;
        }

        public static explicit operator float(Rational r)
        {
            return (float)r.numerator / r.denominator;
        }

        public static explicit operator Rational(float f)
        {
            return new Rational((int)Math.Round(f * 10000), 10000);
        }
    }

    class Program
    {
        static void Main()
        {
            Rational a = new Rational(1, 2);
            Rational b = new Rational(1, 3);

            Console.WriteLine("a = " + a + ", b = " + b);
            Console.WriteLine("a + b = " + (a + b));
            Console.WriteLine("a - b = " + (a - b));
            Console.WriteLine("a * b = " + (a * b));
            Console.WriteLine("a / b = " + (a / b));
            Console.WriteLine("a % b = " + (a % b));
            Console.WriteLine("a == b: " + (a == b));
            Console.WriteLine("a != b: " + (a != b));
            Console.WriteLine("a < b: " + (a < b));
            Console.WriteLine("a > b: " + (a > b));
            Console.WriteLine("a <= b: " + (a <= b));
            Console.WriteLine("a >= b: " + (a >= b));
            Console.WriteLine("1/2 == 2/4: " + a.Equals(new Rational(2, 4)));

            Rational c = new Rational(1, 2);
            c++;
            Console.WriteLine("c++ для 1/2: " + c);
            c--;
            c--;
            Console.WriteLine("c-- два раза: " + c);

            Console.WriteLine("(float)a = " + (float)a);
            Console.WriteLine("(int) от 7/2 = " + (int)new Rational(7, 2));
            Console.WriteLine("Rational из int 5: " + (Rational)5);
            Console.WriteLine("Rational из float 0,75: " + (Rational)0.75f);
        }
    }

}
