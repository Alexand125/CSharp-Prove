using System;
namespace CSharpPrøve
{
    class Program
    {
        static void Main(string[] args)
        {

            // Del 1
            // 1.
            int x = 15;
            if (x > 10)
            {
                Console.WriteLine("Tallet er stort");
            }

            // 2.
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(i);
            }

            // 3.
            static void MinMetode()
            {
                Console.WriteLine("Hei verden!");
            }
            MinMetode();

            // 4.
            string[] navner = { "Alan", "Benjamin", "Sebastian" };
            for (int i = 0; i < navner.Length; i++)
            {
                Console.WriteLine(navner[i]);
            }

            // Del 2
            // 5.
            Console.WriteLine("Gi et tall: ");
            int gittTall = Convert.ToInt32(Console.ReadLine());
            if (gittTall > 0)
            {
                Console.WriteLine("Tallet er Positivt");
            }
            else if (gittTall < 0)
            {
                Console.WriteLine("Tallet er Negativt");
            }
            else
                Console.WriteLine("Tallet er Null");

            // 6.
            int f = 5;
            while (f > 0)
            {
                Console.WriteLine(f);
                f--;
            }

            // 7.

            // 8.

            // 9.
            int[] taller = { 3, 7, 2, 9 };
            Console.WriteLine(taller.Sum());

            // Del 3
            // 10.

            // 11.

            // 12.

            // 13.

            // 14.
        }
    }
}