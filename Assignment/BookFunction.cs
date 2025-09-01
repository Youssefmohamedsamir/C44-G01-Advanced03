using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    public class BookFunction
    {
        public static string GetTitle(Book? B){ return B?.Title ?? "No Title";}

        public static string GetAuthors(Book B)
        {
            if (B is not null)
            {
                
                for (int i = 0; i < B?.Authors?.Length; i++)
                {
                    return $"{B.Authors[i]}";

                }
                
            }
            return "Not Found";
        }


        public static string GetPrice(Book B){return B.Price.ToString();}



        public static int GetISBN (Book B){ return B.ISBN; }

        public static DateTime GetPublicationDate(Book B){return  B.PublicationDate = DateTime.Now;}




    }
}
