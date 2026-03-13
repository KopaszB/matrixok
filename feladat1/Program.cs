using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Adja meg az n értékét: ");
            int.TryParse(Console.ReadLine(), out int n);

            int[,] matrix = new int[n,n];
            int[] atlo = new int[n];

            Random r = new Random();
            //mátrix feltöltése
            //int matrixOsszeg = 0;
            for (int i = 0; i < n; i++) 
            {
                for (int j = 0; j < n; j++)
                {
                    matrix[i, j] = r.Next(-10, 21);
                    if (i == j)
                    {
                        //matrixOsszeg += matrix[i, j];
                        atlo[i] = matrix[i, j];
                    }
                    
                }
            }
            //mátrix kiíratása konzolra
            for (int i = 0; i < n; i++)
            {
                int osszeg = 0;
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"{matrix[i,j],4}");
                    osszeg += matrix[i,j];
                }
                Console.WriteLine($" | Sor összege: {osszeg}");
            }
            //Console.WriteLine($"Az átlóban lévő számok átlaga: {(double)matrixOsszeg/n:f2}");
            Console.WriteLine($"Az átlóban lévő számok átlaga: {atlo.Average():f2}");


            Console.ReadKey();
        }
    }
}
