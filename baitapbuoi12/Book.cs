namespace baitapbuoi12;

public class Book
{
    public string Title;
    public string Author;
    public double Price;

    public Book(
        string Title,
        string Author,
        double Price)
    {
        this.Title = Title;
        this.Author = Author;
        this.Price = Price;
    }
    
    public void Info()
    {
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Price: {Price}");
    }
}