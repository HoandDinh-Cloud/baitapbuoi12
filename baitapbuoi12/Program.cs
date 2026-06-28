// See https://aka.ms/new-console-template for more information

using System.Runtime.InteropServices;
using System.Security.Cryptography;
using baitapbuoi12;
//BaiTap1: Tao Class Student
Student s1 = new Student("Hoang", 27);
Student s2 = new Student("Nguyen", 29);

s1.Run();
s2.Run();

//BaiTap2: Tao Class Rectangle
Rectangle r3 = new Rectangle(5,7);
Rectangle r4 = new Rectangle(3,7);

r3.Calculate();
r4.Calculate();

//BaiTap3: Constructor
Book a1 = new Book("Pride & Prejudice","Jane Austen",210000);
a1.Info();

//BaiTap4: Overloading Constructor
Employee a2 = new Employee("Anthony", 35000000);
a2.Print();
Employee a3 = new Employee("Javier");
a3.Print();

//BaiTap5: Property
//Tao private age. Với phần nhập là public Age
s1.DisplayAgePrivate();
s1.Name = "Binh";
s1.Age = 130; // Test giá trị
s1.Age = -7; 
s1.DisplayAgePrivate();
Console.WriteLine(s1.Name);
//s1.age = 13; //ko the truy cap dc
s1.DisplayAgePrivate();

//BaiTap6: Static
Console.WriteLine($"Tổng số sinh viên là: {Student.Count}");

//BaiTap7: Access Modifier
BankAccount b1 = new BankAccount("Leo",1500);
b1.ShowBalance();
b1.Deposit(1800);
b1.Withdraw(100);

//BaiTap8: this
Car c1 = new Car("Tesla", 2026);
Console.WriteLine(c1.Brand);
Console.WriteLine(c1.Year);
//BaiTap9: Product
Product p1 = new Product("TV", 5000000, 12);
Product p2 = new Product("Camera", 9000000, 2);
p1.TotalValue(5000000, 2);
p2.TotalValue(9000000, 2);

//BaiTap10: Tong hop
Student sp1 = new Student("Nguyen Van A", 9, 8, 7);
Student sp2 = new Student("Nguyen Van B", 4, -2, 5);
Student sp3 = new Student("Nguyen Van C", 8.5, 7, 6);

Console.WriteLine(sp1.Average());
Console.WriteLine(sp2.Rank());

sp1.Display();
sp2.Display();
sp3.Display();

////BaiTap11: Thu thach
//Read-only balance , no Ower

BankAccount acc1 = new BankAccount();
acc1.Display();
acc1.Withdraw11(100);
acc1.Deposit11(500);
acc1.Withdraw11(200);
acc1.Display();
