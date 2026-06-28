namespace baitapbuoi12;

public class Rectangle
{
    public double Width;
    public double Height;

    public Rectangle(int Width, int Height)
    {
        this.Width = Width;
        this.Height = Height;
    }

    public void Calculate()
    {
        Console.WriteLine($"Rectangle: {Width}, {Height}");
        Console.WriteLine($"Area = {Width} x {Height} = {Width * Height}");
        Console.WriteLine($"Perimeter = ({Width} + {Height}) * 2 = {(Width + Height ) *2}");
    }
}