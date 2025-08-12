namespace C44_G03_C_ADV03
{
public class LibraryEngine
{
    #region User Defined 
    public static void ProcessBooksUserDefined(List<Book> blist, BookDelegate fPtr)
    {
        foreach (Book b in blist)
        {
            Console.WriteLine(fPtr(b));
        }
    }
    #endregion

    #region BCL Delegates
    public static void ProcessBooksBCL(List<Book> blist, Func<Book, string> fPtr)
    {
        foreach (Book b in blist)
        {
            Console.WriteLine(fPtr(b));
        }
    }
    #endregion

    #region Anonymous Method (GetISBN)
    public static void ProcessBooksAnonymous(List<Book> blist, Delegate fPtr)
    {
        foreach (Book b in blist)
        {
            Console.WriteLine(((Func<Book, string>)fPtr)(b));
        }
    }
        #endregion

        #region Lambda Expression (GetPublishDate)
        public static void ProcessBooksLambda(List<Book> blist, Func<Book, string> fPtr)
    {
        foreach (Book b in blist)
        {
            Console.WriteLine(fPtr(b));
        }
    }
    #endregion
}
}