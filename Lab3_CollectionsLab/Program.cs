
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // PART 1: LIST OPERATIONS

        List<string> fruits = new List<string>()
        {
            "Apple",
            "Banana",
            "Orange",
            "Grapes",
            "Papaya"
        };

        Console.WriteLine("Original Fruit List:");

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        // Adding a fruit
        fruits.Add("Mango");

        // Removing a fruit
        fruits.Remove("Papaya");

        Console.WriteLine("\nUpdated Fruit List:");

        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }


        // PART 2: DICTIONARY OPERATIONS

        Dictionary<string, int> fruitPrices =
            new Dictionary<string, int>()
        {
            { "Apple", 100 },
            { "Banana", 40 },
            { "Orange", 60 },
            { "Mango", 80 },
            { "Grapes", 70 }
        };

        Console.WriteLine("\nFruit Prices:");

        int totalPrice = 0;

        foreach (KeyValuePair<string, int> fruit in fruitPrices)
        {
            Console.WriteLine(fruit.Key + " - " + fruit.Value);

            totalPrice = totalPrice + fruit.Value;
        }

        // Displaying total price
        Console.WriteLine("Total price: " + totalPrice);
    }
}
