using System;

struct MyStruct
{
    public int Value;
}

class MyClass
{
    public int Value;
}

class Program
{
    // Function that receives a struct by reference and can modify the original
    static void ModifyStruct(ref MyStruct s)
    {
        s.Value += 100;
    }

    // Function that receives a class and can modify the original object
    static void ModifyClass(MyClass c)
    {
        c.Value += 100;
    }

    // Function that receives a struct by value (won't affect the original)
    static void ModifyStructCopy(MyStruct s)
    {
        s.Value += 50;
    }

    static void Main()
    {
        Console.WriteLine("=== Demo: Assignment between variables ===");
        MyStruct struct1 = new MyStruct { Value = 10 };
        MyStruct struct2 = struct1; // copy by value
        struct2.Value = 20;

        Console.WriteLine($"struct1.Value = {struct1.Value}"); // 10
        Console.WriteLine($"struct2.Value = {struct2.Value}"); // 20

        MyClass class1 = new MyClass { Value = 10 };
        MyClass class2 = class1; // reference copy
        class2.Value = 20;

        Console.WriteLine($"class1.Value = {class1.Value}"); // 20
        Console.WriteLine($"class2.Value = {class2.Value}"); // 20

        Console.WriteLine("\n=== Demo: Passing to a function ===");
        ModifyStructCopy(struct1);
        Console.WriteLine($"struct1 after ModifyStructCopy = {struct1.Value}"); // still 10

        ModifyStruct(ref struct1);
        Console.WriteLine($"struct1 after ModifyStruct(ref) = {struct1.Value}"); // 110

        ModifyClass(class1);
        Console.WriteLine($"class1 after ModifyClass = {class1.Value}"); // 120
    }
}
