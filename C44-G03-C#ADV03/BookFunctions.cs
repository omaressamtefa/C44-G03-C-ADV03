using C44_G03_C_ADV03;

namespace C44_G03_C_ADV03
{
    public class BookFunctions
{
    public static string GetTitle(Book b)
    {
        return b.ToString();
    }

    public static string GetAuthors(Book b)
    {
        return b.GetAuthors();
    }

    public static string GetPrice(Book b)
    {
        return b.GetPrice();
    }
}
}