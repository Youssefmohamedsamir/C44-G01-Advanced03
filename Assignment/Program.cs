namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region User Defined

            //    List<Book> books = new List<Book>()
            //{
            //    new Book(1, "Clean Code", ["Youssef" ] , DateTime.Now, 300),
            //    new Book(2, "C# in Depth", ["Mohamed" ], DateTime.Now, 450),
            //    new Book(3, "The Pragmatic Programmer", ["Kalid", "Mona" ] , DateTime.Now, 250)
            //};


            //    LiberaryEngine.ProcessBooks(books, BookFunction.GetTitle);


            //    LiberaryEngine.ProcessBooks(books, BookFunction.GetAuthors);


            //    LiberaryEngine.ProcessBooks(books, BookFunction.GetPrice);
            //}



            #endregion

            #region Anonymous Function

            //    List<Book> books = new List<Book>()
            //{
            //    new Book(1, "Clean Code", ["Youssef" ] , DateTime.Now, 300),
            //    new Book(2, "C# in Depth", ["Mohamed" ], DateTime.Now, 450),
            //    new Book(3, "The Pragmatic Programmer", ["Kalid", "Mona" ] , DateTime.Now, 250)
            //};


            //    LiberaryEngine.ProcessBooks(books, delegate (Book B) { return B?.Title ?? "No Title"; });


            //    LiberaryEngine.ProcessBooks(books, delegate (Book B)
            //{
            //    if (B is not null)
            //    {

            //        for (int i = 0; i < B?.Authors?.Length; i++)
            //        {
            //            return $"{B.Authors[i]}";

            //        }

            //    }
            //    return "Not Found";
            //});


            //LiberaryEngine.ProcessBooks(books, delegate (Book B) { return B.Price.ToString(); });




            //LiberaryEngine.ProcessBooks(books, delegate (Book B) { return B.ISBN.ToString(); });





            #endregion

            #region Lamda Expression
//            List<Book> books = new List<Book>()
//        {
//            new Book(1, "Clean Code", ["Youssef" ] , DateTime.Now, 300),
//            new Book(2, "C# in Depth", ["Mohamed" ], DateTime.Now, 450),
//            new Book(3, "The Pragmatic Programmer", ["Kalid", "Mona" ] , DateTime.Now, 250)
//        };


//            LiberaryEngine.ProcessBooks(books, (Book B) => B?.Title ?? "No Title");


//            LiberaryEngine.ProcessBooks(books, (Book B) =>
//            {
//                if (B is not null)
//                {

//                    for (int i = 0; i < B?.Authors?.Length; i++)
//                    {
//                        return $"{B.Authors[i]}";

//                    }

//                }
//                return "Not Found";
//            });


//            LiberaryEngine.ProcessBooks(books, (Book B) => B.Price.ToString());


//            LiberaryEngine.ProcessBooks(books, (Book B) => B.ISBN.ToString());


//            LiberaryEngine.ProcessBooks(books, (Book B) => B.PublicationDate.ToShortTimeString());
//)



            #endregion

        }
    }
}
