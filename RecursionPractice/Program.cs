using System;

namespace RecursionPractice
{
    internal class Program
    {
        static void PrintArrayRecursive(in int[] arr, int i)
        {
            Console.Write(arr[i] + " ");

            if (i >= arr.Length-1)
                return;

            i++;
            PrintArrayRecursive(arr,i);
        }
        static void SumArrayRecursive(in int[] arr, int i,int sum)
        {
            sum += arr[i];

            if (i >= arr.Length - 1)
            {
                Console.WriteLine("Сумма элементов массива: " + sum);
                return;
            }

            i++;
            SumArrayRecursive(arr, i, sum);
        }
        static int SumDigitsRecursive(int number)
        {
            if (number < 10)
            { return number; }

            return (number % 10) + SumDigitsRecursive(number / 10);
        }


        static void Main(string[] args)
        {
            int sum = 0;
            int i = 0;
            int[] arr = { 4, 6, 2, 1, 9 };

            Console.WriteLine("Какую функцию вы хотите использовать?\n\n" +
                "1. Вывод массива с помощью рекусрсии\n" +
                "2. Найти сумму элементов массива с помощью рекурсии\n" +
                "3. Найти сумму цифр числа с помощью рекурсии");
            int coice = int.Parse(Console.ReadLine());

            switch (coice)
            {
                case 1:
                    {
                        PrintArrayRecursive(in arr,i);
                        break;
                    }
                case 2:
                    {
                        SumArrayRecursive(in arr, i, sum);
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("Введите число для суммы его цифр: ");
                        int number = int.Parse(Console.ReadLine());
                        sum = SumDigitsRecursive(number);
                        Console.WriteLine("Сумма цифр: " + sum);
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Такого действия нет!");
                        break;
                    }
            }
        }
    }
}
