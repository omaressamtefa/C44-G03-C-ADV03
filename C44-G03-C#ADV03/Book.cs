namespace C44_G03_C_ADV03
{
    public class Book
{
    public string ISBN { get; set; }
    public string[] Authors { get; set; }
    public DateTime PublicationDate { get; set; }
    public decimal Price { get; set; }

    public Book(string ISBN, string[] Authors, DateTime PublicationDate, decimal Price)
    {
        this.ISBN = ISBN;
        this.Authors = Authors;
        this.PublicationDate = PublicationDate;
        this.Price = Price;
    }

    public string GetISBN()
    {
        return ISBN;
    }

    public string GetAuthors()
    {
        return string.Join(", ", Authors);
    }

    public string GetPublicationDate()
    {
        return PublicationDate.ToString();
    }

    public string GetPrice()
    {
        return Price.ToString();
    }

    public override string ToString()
    {
        return $"ISBN: {ISBN}, Authors: {string.Join(", ", Authors)}, Publication Date: {PublicationDate}, Price: {Price}";
    }
}
}