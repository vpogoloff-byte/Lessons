using System;


namespace ArrayRevers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = { 4, 1, 23, 5, 8 };
            int[] arr2 = new int [arr.Length];

            int i = 0;
            int j = arr.Length-1;
            for (; i < arr.Length && j >= 0; i++,j--)
            {

                    arr2[i] = arr[j];
            }

            for (i = 0;i < arr2.Length; i++)
            {
                Console.Write(arr2[i] + " ");
            }
        }
    }
}
