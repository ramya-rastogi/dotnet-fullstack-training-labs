
Console.Write("Enter first number: ");
double num1 = double.Parse(Console.ReadLine()!);

Console.Write("Enter second number: ");
double num2 = double.Parse(Console.ReadLine()!);

Console.Write("Choose operation (+,-,*,/): ");
string operation = Console.ReadLine()!;

double result = 0;

if (operation == "+")
{
    result = num1 + num2;
    Console.WriteLine("Result: " + result);
}
else if (operation == "-")
{
    result = num1 - num2;
    Console.WriteLine("Result: " + result);
}
else if (operation == "*")
{
    result = num1 * num2;
    Console.WriteLine("Result: " + result);
}
else if (operation == "/")
{
    if (num2 == 0)
    {
        Console.WriteLine("Cannot divide by zero");
    }
    else
    {
        result = num1 / num2;
        Console.WriteLine("Result: " + result);
    }
}
else
{
    Console.WriteLine("Invalid operation");
}
