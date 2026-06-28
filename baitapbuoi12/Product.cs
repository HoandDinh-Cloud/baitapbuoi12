namespace baitapbuoi12;

public class Product
{
    public string Name;
    public double Price;
    public double Quantity;

    public Product(string name, double price, double quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public void TotalValue(double price, double quantity)
    {
        double TotalValue = price * quantity;
        Console.WriteLine($"Total value is {Price} * {Quantity} = {TotalValue}");
    }
}