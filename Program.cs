using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fasl_7_tamrin_ha
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Number : ");
            int number = Convert.ToInt32(Console.ReadLine());

            for (int i = 1; i <= number; i++)
            {
                Console.Write(PositiveOrNegative(i));
            }
            Console.WriteLine();



            //tamrin 1
            //Console.Write("Enter Number Base : ");
            //decimal bas = Convert.ToDecimal(Console.ReadLine());
            //Console.Write("Enter Number Exp : ");
            //long exp = Convert.ToInt64(Console.ReadLine());
            //Console.WriteLine($"{bas}^{exp} = {MyPow(bas, exp):F3}");
        }
        //static decimal MyPow(decimal b, long v)
        //{
        //    if (v == 0) return 1;
        //    return b * MyPow(b, v - 1);
        //}
        static int fibnumber(int addtabiee)
        {
            if (addtabiee == 1) { return 1; }
            if (addtabiee == 2) { return 2; }
            else
            {
                return fibnumber(addtabiee - 1) + fibnumber(addtabiee - 2);
            }
        }
        static char PositiveOrNegative(int addtabiee)
        {
            int[] fibonaha = new int[30];
            for (int i = 0; i < fibonaha.Length; i++)
            {
                fibonaha[i] = fibnumber(i + 1);
            }

            if (fibonaha.Contains(addtabiee))
            {
                return '+';
            }
            else
            {
                return '_';
            }
        }
    }
}
