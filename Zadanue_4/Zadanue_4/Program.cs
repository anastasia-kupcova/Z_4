using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanue_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задача 1
            Book MyBook = new Book();

            MyBook.title = "Война и мир";
            MyBook.author = "Лев Толстой";
            MyBook.year = 1869;

            MyBook.GetInfo();

            Book unknownBook = new Book();
            unknownBook.GetInfo();

            Console.WriteLine();

            // Задача 2
            Visitor person_one = new Visitor("Анна");
            Visitor person_two = new Visitor("Борис");
            Visitor person_three = new Visitor("Виктор");

            person_one.PrintInfo();
            person_two.PrintInfo();
            person_three.PrintInfo();

            Visitor.ShowTotalVisitors();
        }
    }
}
