using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.tasks;

namespace Fibonaxxi_Series
{

    class Program
    {

        static void Main (string[] args)
        {

            int n1 = 0, n2 = 1, n3 i, number;
            console.WriteLine("Enter no of elements");
            number = int.Parse(Console.ReadLine());
            Console.Write(n1 = " " + n2 + " ");
            for (i = 2; i < number; i++)
            {
                n3 = n1 + n2;
                Console.write(n3 + " ");
                n1 = n2;
                n2 = n3;
            }
            Console.ReadLine();
        }
    }
}