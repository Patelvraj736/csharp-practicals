using BranchingLoopingDemo.Enums;
using BranchingLoopingDemo.Models;

namespace BranchingLoopingDemo
{
    public class Program
    {
        static void Main()
        {
            Student student = new Student();
            Console.WriteLine("Enter Student Name: ");
            student.name = Console.ReadLine();

            Console.WriteLine("Enter 5 Marks:");
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Mark {i}: ");
                student.marks[i] = Convert.ToDecimal(Console.ReadLine());
            }

            Console.WriteLine("Choose Option:");
            Console.WriteLine("1 Aggregate");
            Console.WriteLine("2 MinMark");
            Console.WriteLine("3 MaximumMark");
            Console.WriteLine("4 Grade");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch ((Options)choice)
            {
                case Options.Aggregate:
                    decimal avg = student.CalculateAveragemarks();
                    Console.WriteLine($"Name: {student.name}, Average: {avg}");
                    break;

                case Options.MinMark:
                    Console.WriteLine("Min Marks: " + student.MinMarks());
                    break;

                case Options.MaximumMark:
                    Console.WriteLine("Max Marks: " + student.MaxMarks());
                    break;

                case Options.Grade:
                    decimal average = student.CalculateAveragemarks();
                    string grade = student.CalculateGrade(average);
                    Console.WriteLine("Grade: " + grade);
                    break;

                default:
                    Console.WriteLine("Wrong option chosen");
                    break;
            }
        }
    }
}
