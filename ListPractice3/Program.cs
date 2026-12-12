using System;
using System.Collections.Generic;
using System.Xml.Schema;

namespace Lessons
{
    internal class ListPractice3
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            List<int> numbers = new List<int>();

            for (int i = 0; i < 10; i++)
            {
                int num = random.Next(100);
                numbers.Add(num);
            }

            int min = numbers[0];
            int max = numbers[0];

            for (int i = 0;i < numbers.Count; i++)
            {
                if (max < numbers[i])
                {
                    max = numbers[i];
                }
                if(min > numbers[i])
                {  
                    min = numbers[i]; 
                }
            }

            Console.Write($"Максимальное число :{max}\n Минимальное число: {min}");
        }
    }
}
