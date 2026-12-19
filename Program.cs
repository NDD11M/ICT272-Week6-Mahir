using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter student ID: ");
        string studentId = Console.ReadLine() ?? "";

        Console.Write("Enter student name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter marks for Subject 1: ");
        double marks1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter marks for Subject 2: ");
        double marks2 = Convert.ToDouble(Console.ReadLine());

        double average = (marks1 + marks2) / 2;

        Console.WriteLine("\n--- Student Results ---");
        Console.WriteLine("Student ID: " + studentId);
        Console.WriteLine("Student Name: " + name);
        Console.WriteLine("Subject 1 Marks: " + marks1);
        Console.WriteLine("Subject 2 Marks: " + marks2);
        Console.WriteLine("Average Marks: " + average);
    }
}
