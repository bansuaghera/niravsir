using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace niravsir
{
    internal class Book
    {
        int bookid;
        string booktitle;
        string bookAuthor;
        int bookPrice;

        public void Book()
       {
            bookid = 1;
            booktitle = "chanakya";
            bookPrice = 300;
            bookAuthor = "chanakya";

       }

    public void showDetail()
        {
            Console.WriteLine("Book id" + bookid);
            Console.WriteLine("Book Author" + bookAuthor);
            Console.WriteLine("Book Price" + bookPrice);
            Console.WriteLine("Book Title" + bookPrice);
        }

    }

}