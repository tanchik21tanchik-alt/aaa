using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace a2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] numbers = new int[15];
            Random random = new Random();
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(-10, 11);
            }
            Console.WriteLine("Массив: ");
            for (int i = 0; i < numbers.Length; i++) 
            { 
                Console.Write(numbers[i] + " "); 
            }
            int PosC = 0;
            int NegC = 0;
            int Zero = 0;
            int possum = 0;
            int NegSum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > 0)
                {
                    PosC++;
                    possum = +numbers[i];
                }
                else if (numbers[i] < 0)
                {
                    NegC++;
                    NegSum =+ numbers[i];
                }
                else { Zero++; }
            }
            Console.WriteLine();
            Console.WriteLine($"Количество положительных чисел: {PosC}, Сумма положительных чисел: {possum}");
            Console.WriteLine($"Количество отрицательных чисел: {NegC}, Сумма отрицательных чисел: {NegSum}");
            Console.WriteLine("Количество нулей: " + Zero);
        }
    }
}
