using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Student: " + name);
        Console.WriteLine("Marks: " + marks);
    }
}
