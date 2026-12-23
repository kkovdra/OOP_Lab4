using System;

namespace Lab4
{
    class MyComplex : IMyNumber<MyComplex>
    {
        private double re;
        private double im;

        public MyComplex(double re, double im)
        {
            this.re = re;
            this.im = im;
        }

        public MyComplex() : this(0, 0) { }

        public MyComplex(MyComplex c) : this(c.re, c.im) { }

        public double Re { get { return re; } }
        public double Im { get { return im; } }

        public MyComplex Add(MyComplex that)
        {
            return new MyComplex(this.re + that.re, this.im + that.im);
        }

        public MyComplex Subtract(MyComplex that)
        {
            return new MyComplex(this.re - that.re, this.im - that.im);
        }

        public MyComplex Multiply(MyComplex that)
        {
            return new MyComplex(this.re * that.re - this.im * that.im,
                                 this.re * that.im + this.im * that.re);
        }

        public MyComplex Divide(MyComplex that)
        {
            double d = that.re * that.re + that.im * that.im;
            if (d == 0)
                throw new DivideByZeroException("Ділення комплексного числа на 0");
            return new MyComplex((this.re * that.re + this.im * that.im) / d,
                                 (this.im * that.re - this.re * that.im) / d);
        }

        public static MyComplex operator +(MyComplex c1, MyComplex c2) { return c1.Add(c2); }
        public static MyComplex operator -(MyComplex c1, MyComplex c2) { return c1.Subtract(c2); }
        public static MyComplex operator *(MyComplex c1, MyComplex c2) { return c1.Multiply(c2); }
        public static MyComplex operator /(MyComplex c1, MyComplex c2) { return c1.Divide(c2); }

        public override string ToString()
        {
            if (im < 0)
                return re + "-" + (-im) + "i";
            return re + "+" + im + "i";
        }
    }
}
