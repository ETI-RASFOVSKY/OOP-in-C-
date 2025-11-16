using System;
using System.Runtime;

struct MyStruct
{
    public int A;
    public double B;
}

class MyClass
{
    public int A;
    public double B;
}

class Program
{
    public static void MemoryAllocationExperiment()
    {
        // Track initial allocation
        long baselineMemory = GC.GetAllocatedBytesForCurrentThread();

        // 1. Allocate an array of integers
        int[] intArray = new int[10000];
        long afterIntArray = GC.GetAllocatedBytesForCurrentThread();

        // 2. Allocate an array of doubles
        double[] doubleArray = new double[10000];
        long afterDoubleArray = GC.GetAllocatedBytesForCurrentThread();

        // 3. Allocate an array of strings (all null initially)
        string[] stringArray = new string[10000];
        long afterStringArray = GC.GetAllocatedBytesForCurrentThread();

        // 4. Allocate arrays of structs with increasing sizes
        MyStruct[] structArray1 = new MyStruct[10000];
        long afterStructArray1 = GC.GetAllocatedBytesForCurrentThread();

        MyStruct[] structArray2 = new MyStruct[20000];
        long afterStructArray2 = GC.GetAllocatedBytesForCurrentThread();

        // 5. Allocate arrays of classes with increasing sizes
        MyClass[] classArray1 = new MyClass[10000];
        for (int i = 0; i < classArray1.Length; i++)
        {
            classArray1[i] = new MyClass();
        }
        long afterClassArray1 = GC.GetAllocatedBytesForCurrentThread();

        MyClass[] classArray2 = new MyClass[20000];
        for (int i = 0; i < classArray2.Length; i++)
        {
            classArray2[i] = new MyClass();
        }
        long afterClassArray2 = GC.GetAllocatedBytesForCurrentThread();

        // Print allocation sizes
        Console.WriteLine($"Baseline Memory: {baselineMemory} bytes");
        Console.WriteLine($"Int Array Allocation: {afterIntArray - baselineMemory} bytes");
        Console.WriteLine($"Double Array Allocation: {afterDoubleArray - afterIntArray} bytes");
        Console.WriteLine($"String Array Allocation: {afterStringArray - afterDoubleArray} bytes");

        Console.WriteLine($"Struct Array 10k Allocation: {afterStructArray1 - afterStringArray} bytes");
        Console.WriteLine($"Struct Array 20k Allocation: {afterStructArray2 - afterStructArray1} bytes");

        Console.WriteLine($"Class Array 10k Allocation: {afterClassArray1 - afterStructArray2} bytes");
        Console.WriteLine($"Class Array 20k Allocation: {afterClassArray2 - afterClassArray1} bytes");
    }

    static void Main(string[] args)
    {
        MemoryAllocationExperiment();
    }
}
