using System;
using System.Numerics;

namespace Lab4
{
    class MyFrac : IMyNumber<MyFrac>, IComparable<MyFrac>
    {
        private BigInteger nom;
        private BigInteger denom;

        public MyFrac(BigInteger nom, BigInteger denom)
        {
            if (denom == 0)
                throw new DivideByZeroException("Знаменник не може дорівнювати 0");
            if (denom < 0)
            {
                nom = -nom;
                denom = -denom;
            }
            BigInteger gcd = BigInteger.GreatestCommonDivisor(nom, denom);
            this.nom = nom / gcd;
            this.denom = denom / gcd;
        }

        public MyFrac(int nom, int denom) : this(new BigInteger(nom), new BigInteger(denom)) { }

        public MyFrac(int n) : this(n, 1) { }

        public MyFrac(MyFrac f) : this(f.nom, f.denom) { }

        public BigInteger Nom { get { return nom; } }
        public BigInteger Denom { get { return denom; } }

        public double DoubleValue { get { return (double)nom / (double)denom; } }

        public MyFrac Add(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom + that.nom * this.denom, this.denom * that.denom);
        }

        public MyFrac Subtract(MyFrac that)
        {
            return new MyFrac(this.nom * that.denom - that.nom * this.denom, this.denom * that.denom);
        }

        public MyFrac Multiply(MyFrac that)
        {
            return new MyFrac(this.nom * that.nom, this.denom * that.denom);
        }

        public MyFrac Divide(MyFrac that)
        {
            if (that.nom == 0)
                throw new DivideByZeroException("Ділення дробу на 0");
            return new MyFrac(this.nom * that.denom, this.denom * that.nom);
        }

        public int CompareTo(MyFrac that)
        {
            return (this.nom * that.denom).CompareTo(that.nom * this.denom);
        }

        public static MyFrac operator +(MyFrac f1, MyFrac f2) { return f1.Add(f2); }
        public static MyFrac operator -(MyFrac f1, MyFrac f2) { return f1.Subtract(f2); }
        public static MyFrac operator *(MyFrac f1, MyFrac f2) { return f1.Multiply(f2); }
        public static MyFrac operator /(MyFrac f1, MyFrac f2) { return f1.Divide(f2); }

        public override string ToString()
        {
            return nom + "/" + denom;
        }
    }
}
