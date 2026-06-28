namespace baitapbuoi12;

public class BankAccount
{
    public string Owner;
    private double _balance;
    
    //Bài 7: Balance cho phép nhập
    public double Balance
    {
        get { return _balance; }
        set
        {
            if (value >= 0)
            { 
                _balance = value;
            }
            else
            {
                Console.WriteLine("Insufficient balance");
            }
        }
    }
    //Bài 11: Balance chỉ cho phép đọc
    private double balance;
    public double ReadOnlyBalance 
    {
        get { return balance; }
    }
    
    //Hàm khởi tạo bài 7 _ Constructor
    public BankAccount(string Owner, double Balance)
    {
        this.Owner = Owner;
        this.Balance = Balance;
    }
    //Hàm khởi tạo bài 11: ko có owner, balance chỉ đọc
    public BankAccount(double InitialBalance = 0)
    {
        if(InitialBalance >= 0 )
        {
            InitialBalance = balance;
        }
        else
        {
            InitialBalance = 0;
        }
    }
    
    //Method
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Deposit {amount} to {Owner}.");
            Console.WriteLine($"{Owner}'s Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("Wrong amount");
        }
    }

    public void Withdraw(double amount)
    {
        if(amount <= Balance)
        {
            Balance -= amount;
            Console.WriteLine($"Withdraw {amount} from {Owner}");
            Console.WriteLine($"{Owner}'s Balance: {Balance}");
        }
        else
        {
            Console.WriteLine("Withdraw amount invalid.");
        }
        
    }

    public void ShowBalance()
    {
        Console.WriteLine($"{Owner}'s Balance: {Balance}");
    }
    
    //Method mà ko có Owner
    public void Deposit11(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposit: + {amount}");
            Console.WriteLine($"New Balance: {balance}");
        }
        else
        {
            Console.WriteLine("Deposit amount invalid.");
        }
    }

    public void Withdraw11(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Withdraw: - {amount}");
            Console.WriteLine($"New Balance: {balance}");
        }
        else
        {
            Console.WriteLine("Withdraw amount invalid.");
        }
    }
    
    public void Display()
    {
        Console.WriteLine($"Your Balance: {balance}");
    }
}