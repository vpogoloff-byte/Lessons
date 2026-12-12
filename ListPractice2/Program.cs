using System;
using System.Collections.Generic;

namespace Lessons
{
    internal class ListPractice2
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int>();
            Console.WriteLine("Введите числа");

            for (int i = 0; i < 5; i++)
            {
                int uno = int.Parse(Console.ReadLine());
                numbers.Add(uno);
            }

            for (int i = numbers.Count - 1; 0 <= i; i--)
            {
                if (numbers[i]%2 == 0)
                {
                    numbers.RemoveAt(i);
                }
            }

            for(int i = 0;i < numbers.Count; i++)
            {
                Console.Write(numbers[i]+" ");
            }

        }
    }
}
