using System;
using System.Collections.Generic;

namespace Lessons
{
    internal class ListPractice1
    {
        static void Main(string[] args)
        {

            List<string> Products = new List<string>();

            Console.WriteLine("Какие продукты вы сегодня купили?(Для выхода напишите stop)");
            while (true)
            {
                string ProductName = Console.ReadLine();

                if (ProductName == "stop")
                {
                    break;
                }

                Products.Add(ProductName);
            }

            Console.WriteLine($"Вы ввели {Products.Count} продуктов");
        }
    }
}
