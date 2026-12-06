
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Creating a list of numbers from 1 to 20
        List<int> numbers = new List<int>();

        for (int i = 1; i <= 20; i++)
        {
            numbers.Add(i);
        }

        // 1. WHERE - Filtering even numbers
        var evenNumbers = numbers.Where(n => n % 2 == 0);

        Console.Write("Even: ");

        foreach (int num in evenNumbers)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine();


        // 2. SELECT - Finding square of every number
        var squares = numbers.Select(n => n * n);

        Console.Write("Squares: ");

        foreach (int num in squares)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine();


        // 3. ORDERBYDESCENDING - Sorting highest to lowest
        var descendingNumbers = numbers.OrderByDescending(n => n);

        Console.Write("Descending: ");

        foreach (int num in descendingNumbers)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine();


        // 4. SUM - Calculating total
        int total = numbers.Sum();

        // 5. MAX - Finding largest number
        int maximum = numbers.Max();

        Console.WriteLine("Sum: " + total);
        Console.WriteLine("Max: " + maximum);
    }
}
