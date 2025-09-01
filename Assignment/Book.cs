using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class Book
    {
       
        public int ISBN { get; set; }
        public string? Title { get; set; }
        public string[]? Authors  { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }


        public Book(int iSBN, string title, string[]? authors, DateTime publicationDate, decimal price)
        {
            ISBN = iSBN;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }

        public override string ToString()
        {
            return $"The Code is {ISBN} and Title is {Title} and Her Authours {Authors} and their PublicationDate is {PublicationDate} and Price is {Price}";
        }



    }
}
