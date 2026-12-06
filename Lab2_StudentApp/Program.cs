
using System;

class Student
{
    // Properties
    public string Name { get; set; }
    public int RollNo { get; set; }
    public double Marks { get; set; }

    // Constructor
    public Student(string name, int rollNo, double marks)
    {
        Name = name;
        RollNo = rollNo;
        Marks = marks;
    }

    // Method to calculate grade
    public string GetGrade()
    {
        if (Marks >= 75)
        {
            return "A";
        }
        else if (Marks >= 50)
        {
            return "B";
        }
        else
        {
            return "C";
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Creating three Student objects
        Student student1 = new Student("Asha", 101, 85);
        Student student2 = new Student("Ravi", 102, 65);
        Student student3 = new Student("Meena", 103, 40);

        // Printing student names and grades
        Console.WriteLine(student1.Name + " - Grade " + student1.GetGrade());
        Console.WriteLine(student2.Name + " - Grade " + student2.GetGrade());
        Console.WriteLine(student3.Name + " - Grade " + student3.GetGrade());
    }
}
