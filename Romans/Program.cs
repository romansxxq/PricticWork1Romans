using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Romans
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> lists = new List<int>();
            Random rnd = new Random();
            for (int i = 0; i < 20; i++)
                lists.Add(rnd.Next(-200,1001));
            Console.WriteLine("List numbers: ");
            foreach(int num in lists)
                Console.Write(num + " ");
            Console.WriteLine();

            int minNum = lists[0];
            int maxNum = lists[0];

            foreach (int num in lists)
            {
                if (num < minNum) minNum = num;
                if (num > maxNum) maxNum = num;
            }
            Console.WriteLine($"Max num: {maxNum}");
            Console.WriteLine($"Min num: {minNum}");
            int evenCount = 0, oddCount = 0;
            foreach (int num in lists)
            {
                if (num % 2 == 0)
                    evenCount++;
                else 
                    oddCount++;
            }
            Console.WriteLine($"Even count: {evenCount}");
            Console.WriteLine($"Odd count: {oddCount}");
        }
    }
}
