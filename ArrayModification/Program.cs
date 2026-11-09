using System;

namespace ArrayModification
{
    internal class Program
    {

        static int[] ResizeArray(int[] arr)
        {
            Console.WriteLine("На сколько элементов изменить массив (+n или -n)");
            int element = int.Parse(Console.ReadLine());
            int newSize = arr.Length + element;

            if (newSize < 0) 
            { 
                Console.WriteLine("Вы ввели отрицательный массив!");
                return arr;
            }

            int[] arr1 = new int [newSize];

            for ( int i = 0 ; i < arr.Length ; i++)
            {
                arr1 [i] = arr [i];
            }
            return arr1;
        }

        static int[] AddStartOrEnd(int [] arr)
        {
            Console.WriteLine("Вы хотите в начало(1) или конец(2)?");
            int choice1 = int.Parse(Console.ReadLine());
            int[] arr1 = new int[arr.Length + 1];
            if (choice1 == 1)
            {
                Console.WriteLine("Какое число добавить в начало массива?");
                int indexStart = int.Parse(Console.ReadLine());

                arr1[0] = indexStart;
                for (int i = 0; i < arr.Length; i++)
                {
                    arr1[i + 1] = arr[i];
                }
                return arr1;
            }

            Console.WriteLine("Какое число добавить в конец массива?");
            int indexEnd = int.Parse(Console.ReadLine());
            arr1[arr1.Length-1] = indexEnd;

            for (int i = 0; i < arr.Length; i++)
            {
                arr1[i] = arr[i];
            }
            return arr1;
        }

        static void RemoveFromStartOrEnd(ref int[] arr, ref int[] arr2)
        {
            Console.WriteLine("Вы хотите удалить начало(1) или конец(2)?");
            int choice1 = int.Parse(Console.ReadLine());
            arr2 = new int[arr.Length - 1];

            if (choice1 == 1)
            {
                for (int i = 0; i < arr2.Length; i++)
                {
                    arr2[i] = arr[i + 1];
                }
            }
            else
            {
                for (int i = 0; i < arr2.Length; i++)
                {
                    arr2[i] = arr[i];
                }
            }
        }

        static void AddAtIndex(ref int[] arr, ref int[] arr2)
        {
            Console.WriteLine("Введите число и его индекс в массиве:");
            int number = int.Parse(Console.ReadLine());
            int index = int.Parse(Console.ReadLine());

            if (arr2.Length < index)
            {
                arr2 = new int [arr2.Length + (index - arr.Length)];
            }

            for (int i = 0; i < arr.Length;i++)
            {
                arr2 [i] = arr[i];
            }

            arr2[index - 1] = number;

            for (int i = 0; i < arr2.Length; i++)
            {
                Console.Write(arr2[i] + "  ");
            }
        }

        static void RemoveAtIndex(ref int[] arr, ref int[] arr2)
        {
            // Сделать 2 фора, один будет сейвит до числа, другой после числа (Число - индекс от пользователя)
            Console.WriteLine("Введите индекс в массиве для удаления:");
            int index = int.Parse(Console.ReadLine());

            if (arr2.Length < index)
            {
                Console.WriteLine("Введите число меньше размера массива. Размер массива: " + arr2.Length);
                index = int.Parse(Console.ReadLine());
            }

            arr2 = new int[arr2.Length - 1];

            for (int i = 0;i < index;i++)
            {
                    arr2[i] = arr[i];
            }

            for (int i = index + 1;  i < arr.Length; i++)
            {
                arr2[i - 1] = arr[i];
            }

            for (int i = 0; i < arr2.Length; i++)
            {
                Console.Write(arr2[i] + "  ");
            }
        }

        static void Main(string[] args)
        {

            int[] arr = { 4, 3, 6, 9 };
            int[] arr2 = new int [arr.Length];
            Console.WriteLine("Какой метод вы хотите вызвать? \n\n" +
                "1. Для изменения размера\n" +
                "2. Для добавления элементов в начало или конец по индексу\n" +
                "3. Для удаления первого или последнего элемента\n" +
                "4. Для добавления или удаления элемента по индексу");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    {
                        arr2 = ResizeArray(arr);
                        break;
                    }
                case 2:
                    {

                        arr2 = AddStartOrEnd(arr);
                        break;
                    }
                case 3:
                    {
                        RemoveFromStartOrEnd(ref arr, ref arr2);
                        break;
                    }
                case 4:
                    {
                        Console.WriteLine("Хотите добавить(1) или удалить(2)?");
                        choice = int.Parse(Console.ReadLine());
                        if (choice == 1)
                        {
                            AddAtIndex(ref arr, ref arr2);
                        }
                        else
                        {
                            RemoveAtIndex(ref arr, ref arr2);
                        }
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Неизвестная операция!");
                        break;
                    }
            }
        }
    }
}
