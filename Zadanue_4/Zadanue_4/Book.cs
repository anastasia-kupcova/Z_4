using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadanue_4
{
    internal class Book
    {
        public String title;
        public String author;
        public int year;

        public Book()
        {
            title = "Неизвестно";
            author = "Неизвестен";
        }

        public void GetInfo()
        {
            Console.WriteLine($" \"{title}\", {author}({year})");
        }
    }
}
