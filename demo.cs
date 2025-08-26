using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace niravsir
{
    internal class demo
    {
        static void Main(string[] args)
        {
            int[] ary = new int[5];
            Console.WriteLine("Enter the array elements");
            int SerchEle = Convert.ToInt32(Console.ReadLine());
            int flag = 0;
            for (int i = 0; i < SerchEle; i++)
            {
                if (ary[i] == SerchEle)
                {
                    flag = 1;
                    break;
                }

            }
            if (flag == 1)
            {
                Console.WriteLine("Element is Found");
            }
            else
            {
                Console.WriteLine("Element is not Found");

            }
        }    

    }
}
