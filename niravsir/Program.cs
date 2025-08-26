using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace niravsir
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] ary = { 1, 2, 3, 4, 5, };
            //int[] arr = new int[5];// declaration of arr
            // intitialize of array element
            //arr[0] = 10;
            //arr[1] = 20;
            //arr[2] = 30;
            //arr[3] = 40;
            //arr[4] = 50;

            //Console.WriteLine(arr[0]);
            //Console.WriteLine(arr[1]);
            //Console.WriteLine(arr[2]);
            //Console.WriteLine(arr[3]);
            //Console.WriteLine(arr[4]);
            int[] ary = new int[5];
            Console.WriteLine("Enter the array elements");
            for (int i = 0; i < ary.Length; i++)
            {
                ary[i] = Int32.Parse(Console.ReadLine());
            }

            foreach (int var in ary)
            {
                Console.WriteLine(var);
            }

        }
    }
}
