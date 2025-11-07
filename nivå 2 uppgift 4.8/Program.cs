using System;

namespace Nivå_2_uppgift_4._8
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur lång ska triangelns sida vara?");
                   int sida = int.Parse(Console.ReadLine());

            for (int i = 0; i <= sida; i++)
            {
                for (int j = 0; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine("");
            }

        }
    }
}
      



