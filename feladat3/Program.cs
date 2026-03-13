using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Add meg a mátrix méretét: ");
            int.TryParse(Console.ReadLine(), out int n);
            int[,] matrix = new int[n, n];
            Random rnd = new Random();
            //mátrix feltöltése
            for (int i = 0; i < n; i++) 
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        matrix[i, j] = 0;
                    }
                    else 
                    {
                        matrix[i, j] = rnd.Next(1,100);
                    }
                }
            }
            //mátrix kiíratása
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matrix[i,j],4}");
                }
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }
}
