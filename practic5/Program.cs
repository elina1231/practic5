using System;

namespace Practice5_Task18
{
    class Program
    {
        static void Main()
        {
            const int size = 10;          
            const int minVal = 0;         
            const int maxVal = 10;        

            int[] array = new int[size];
            Random rnd = new Random();

            for (int i = 0; i < size; i++)
            {
                array[i] = rnd.Next(minVal, maxVal + 1);
            }

            Console.WriteLine("Исходный массив:");
            foreach (int num in array)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine("\n");

            int[] count = new int[maxVal + 1]; 
            foreach (int num in array)
            {
                count[num]++;
            }

            Console.WriteLine("Статистика встречаемости чисел:");
            for (int i = 0; i <= maxVal; i++)
            {
                Console.WriteLine($"Число {i,2} встречается {count[i]} раз(а)");
            }
        }
    }
}