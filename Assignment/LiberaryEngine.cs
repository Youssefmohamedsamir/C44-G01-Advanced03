using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{

    public delegate string BookDelegate(Book str);
    public class LiberaryEngine
    {
        public static void ProcessBooks (List<Book> bList , BookDelegate? fptr )
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fptr(B));
            }
        }
    }
}
