using System;
using System.Text;

namespace Lab4
{
    class Program
    {
        static void testAPlusBSquare<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
            T aPlusB = a.Add(b);
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("(a + b) = " + aPlusB);
            Console.WriteLine("(a+b)^2 = " + aPlusB.Multiply(aPlusB));
            Console.WriteLine(" = = = ");
            T curr = a.Multiply(a);
            Console.WriteLine("a^2 = " + curr);
            T wholeRightPart = curr;
            curr = a.Multiply(b); 
            curr = curr.Add(curr); 
            Console.WriteLine("2*a*b = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            curr = b.Multiply(b);
            Console.WriteLine("b^2 = " + curr);
            wholeRightPart = wholeRightPart.Add(curr);
            Console.WriteLine("a^2+2ab+b^2 = " + wholeRightPart);
            Console.WriteLine("=== Finishing testing (a+b)^2=a^2+2ab+b^2 with a = " + a + ", b = " + b + " ===");
        }

        static void testSquaresDifference<T>(T a, T b) where T : IMyNumber<T>
        {
            Console.WriteLine("=== Starting testing (a-b)=(a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            T aMinusB = a.Subtract(b);
            Console.WriteLine("(a - b) = " + aMinusB);
            Console.WriteLine(" = = = ");
            T aSquare = a.Multiply(a);
            Console.WriteLine("a^2 = " + aSquare);
            T bSquare = b.Multiply(b);
            Console.WriteLine("b^2 = " + bSquare);
            T top = aSquare.Subtract(bSquare);
            Console.WriteLine("a^2-b^2 = " + top);
            T aPlusB = a.Add(b);
            Console.WriteLine("a+b = " + aPlusB);
            try
            {
                Console.WriteLine("(a^2-b^2)/(a+b) = " + top.Divide(aPlusB));
            }
            catch (DivideByZeroException e)
            {
                Console.WriteLine("Помилка: " + e.Message);
            }
            Console.WriteLine("=== Finishing testing (a-b)=(a^2-b^2)/(a+b) with a = " + a + ", b = " + b + " ===");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            testAPlusBSquare(new MyFrac(1, 3), new MyFrac(1, 6));
            testAPlusBSquare(new MyComplex(1, 3), new MyComplex(1, 6));

            testSquaresDifference(new MyFrac(1, 3), new MyFrac(1, 6));
            testSquaresDifference(new MyComplex(1, 3), new MyComplex(1, 6));

            Console.WriteLine();
            Console.WriteLine("Перевірка ділення на 0 (a + b = 0):");
            testSquaresDifference(new MyFrac(1, 2), new MyFrac(-1, 2));
            testSquaresDifference(new MyComplex(2, 5), new MyComplex(-2, -5));

            Console.WriteLine();
            Console.WriteLine("Сортування дробів (IComparable<MyFrac>):");
            MyFrac[] fracs = { new MyFrac(3, 4), new MyFrac(-1, 2), new MyFrac(5, 6), new MyFrac(1, 3), new MyFrac(2, 8) };
            Console.WriteLine("До:    " + string.Join("  ", (object[])fracs));
            Array.Sort(fracs);
            Console.WriteLine("Після: " + string.Join("  ", (object[])fracs));

            Console.WriteLine();
            Console.WriteLine("Оператори: 1/3 + 1/6 = " + (new MyFrac(1, 3) + new MyFrac(1, 6)));
            Console.WriteLine("Оператори: (1+3i) * (1+6i) = " + (new MyComplex(1, 3) * new MyComplex(1, 6)));

            Console.ReadKey();
        }
    }
}
