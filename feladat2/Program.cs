using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace feladat2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[,] matrix = new double[4, 7];
            double[] oszlopOsszeg = new double[7];
            Random rnd = new Random();
            
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                double sorOsszeg = 0;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = rnd.NextDouble()*2-1;
                    Console.Write($"{Math.Round(matrix[i,j],2),6}");
                    sorOsszeg += matrix[i, j];
                    oszlopOsszeg[j] += matrix[i,j];
                }
                Console.WriteLine($" | Sor összege: {sorOsszeg:f2}");

                Console.WriteLine();
            }
            Console.WriteLine(new String('-',65));
            for (int i = 0; i < oszlopOsszeg.Length; i++)
            {
                Console.Write($"{Math.Round(oszlopOsszeg[i], 2),6}");
            }


            Console.ReadKey();
        }
    }
}
