using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanue_4
{
    internal class Visitor
    {
        public String name;
        public static int totalVisitors;

        public Visitor(String visitorname)
        {
            name = visitorname;
            totalVisitors++;
        }

        public void PrintInfo()
        {
            Console.WriteLine(name);
        }

        public static void ShowTotalVisitors()
        {
            Console.WriteLine($"Общее количество посетителей: {totalVisitors}");
        }
    }
}
