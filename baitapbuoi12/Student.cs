using System.Runtime.CompilerServices;

namespace baitapbuoi12;

public class Student
{
    public string Name;

    private int age;
    public int Age{
        get
        {
            return age;
        } set
        {
            if (value > 0 && value < 120)
            {
                age = value;
            }
            else
            {
                Console.WriteLine($"This is not a valid age.");
            }
        }
    }

    public static int Count = 0;

    
    private double math;
    private double physics;
    private double chemistry;
    
//Kiểm tra điểm có hợp lệ ko?
    public double ValidScore(double value, string subject)
    { if (value < 0 || value > 10)
            {
                Console.WriteLine($"{subject} Value invalid.");
                return 0;
            }
            else return value;
        }

    public double Math
    {
        get{return math;}
        set{math = ValidScore(value, "Math");}
    }

    public double Physics
    {
        get{return physics;}
        set{physics = ValidScore(value, "Physics");}
    }
    public double Chemistry
    {
        get{return chemistry;}
        set{chemistry= ValidScore(value, "Chemistry");}
    }
    
    //Hàm khởi tạo _ Constructor
   public Student()
    {
        Count++; // Hàm không tham số, ko chạy +0
    }
    public Student(string Name, int Age )
    {
        this.Name = Name;
        this.Age = Age;
        Count++; // Hàm có tham số, chạy 2 lần +2
    }
    //Method
    public void Run()
    {
        Console.WriteLine($"{Name} is {Age} years old.");
    }

    public void DisplayAgePrivate()
    {
        Console.WriteLine($"Private age : {age}");
    }

    public Student(string Name, double Math, double Physics, double Chemistry)
    {
        this.Name = Name;
        this.Math = Math;
        this.Physics = Physics;
        this.Chemistry = Chemistry;
    }
    //Method
    public double Average()
    {
       return ( Math + Physics + Chemistry) /3 ;
       
    }

    public string Rank ()
    {
        double average = Average();
        
        if (average >= 8)
        { return "Gioi"; }
        else if (average >= 6.5)
        { return "Kha"; }
        else if (average >= 5)
        { return "Trung binh"; }
        else { return"Yeu";}
    }

    public void Display()
    {
        Console.WriteLine($"{Name} Average : { Average() :F1} points.");
        Console.WriteLine($"Rank: {Rank()}");
    }
}


