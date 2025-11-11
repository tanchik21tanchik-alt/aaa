using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лгна
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] num = new int[20];
            Random random = new Random();
            for (int i = 0; i < num.Length; i++)
            {
                num[i] = random.Next(1, 101);
            }
            Console.WriteLine("Массив: ");
            for (int i = 0; i < num.Length; i++)
            {
                Console.Write(num[i] + " ");
            }
            Console.WriteLine();
            int max = num[0];
            int min = num[0];          
            int maxI = 0;
            int minI = 0;
            for (int i = 1; i < num.Length; i++)
            {
                if (num[i] > max)
                {                   
                    
                    max = num[i];
                    maxI = i;
                }
                if (num[i] < min) 
                { min = num[i];
                    minI = i;
                }
            }
            int dupl = 0;
            for (int i = 0; i < num.Length && dupl == 0; i++)
            {
                for (int j = i + 1; j < num.Length && dupl == 0; j++)
                {
                    if (num[i] == num[j])
                    {
                        dupl = 1;
                    }
                }
            }
            int k  = 0;
            for (int i = 0; i < num.Length; i++)
            {
                if (num[i] > k && num[i] < max)
                {
                    k = num[i];
                }
            }
            Console.WriteLine("Максимальный элемент: " + max);
            Console.WriteLine("Минимальный элемент: " + min);
            Console.WriteLine("Минимальный индекс: " + minI);
            Console.WriteLine("Максимальный индекс: " + maxI);
            Console.WriteLine("Наличие дубликатов: " + (dupl > 0 ? "Да" : "Нет"));
            Console.WriteLine("Второй по величине элемент: " + k);
        }
    }
}
