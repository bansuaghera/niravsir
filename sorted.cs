using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace niravsir
{
    internal class sorted
    {
        static void Main(string[] args)
        {
            int[] ary = new int[5];
            Console.WriteLine("Enter the array elements");
            for(int i =0; i<ary.Length;i++)
            {
                for(int j = i+1;j<ary.Lenght;j++)
                {
                    if (ary[i]> ary[j])
                    {
                        int temp = ary[i];
                        ary[i] = ary[j];
                        ary[j] = temp;

                    }
                }
            }
        }
        
        Console.WriteLine("Sorted Array Elements:");
        for(int i=0;)
    }
}
