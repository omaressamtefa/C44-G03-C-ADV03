using System;

namespace C44_G03_C_ADV03
{
    

internal class Program
{
    static void Main(string[] args)
    {
        List<Book> books = new List<Book>
            {
                new Book("978-0-7475-3269-9", new string[] { "Omar Essam" }, new DateTime(2003, 6, 7), 19.99m),
                new Book("978-0-553-29698-3", new string[] { "Frank Ribery" }, new DateTime(1965, 8, 1), 15.99m),
                new Book("978-0-7432-7356-5", new string[] { "Naguib mahfouz" }, new DateTime(1996, 8, 10), 25.99m)
            };

        #region User Defined 
        LibraryEngine.ProcessBooksUserDefined(books, BookFunctions.GetTitle);
        #endregion

        #region BCL Delegates
        LibraryEngine.ProcessBooksBCL(books, BookFunctions.GetTitle);
        #endregion

        #region Anonymous Method (GetISBN)
        Delegate anonDelegate = delegate (Book b) { return b.GetISBN(); };
        LibraryEngine.ProcessBooksAnonymous(books, anonDelegate);
        #endregion

        #region Lambda Expression (GetPublicationDate)
        LibraryEngine.ProcessBooksLambda(books, b => b.GetPublicationDate());
        #endregion
    }
}
}