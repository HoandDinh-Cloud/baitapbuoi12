namespace baitapbuoi12;

public class Employee
{
    public string Name;
    public double Salary;

    public Employee()
    {
        //Empty
    }

    public Employee(string Name)
    {
        this.Name = Name;
    }

    public Employee(string Name, double Salary)
    {
        this.Name = Name;
        this.Salary = Salary;
    }

    public void Print()
    {
        Console.WriteLine($"Name: {this.Name}");
        Console.WriteLine($"Salary: {this.Salary}");
    }
}