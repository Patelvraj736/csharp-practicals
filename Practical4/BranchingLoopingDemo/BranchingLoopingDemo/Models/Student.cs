namespace BranchingLoopingDemo.Models;
public class Student
{
    public string? name;
    public decimal[] marks = new decimal[5];
    public static decimal AverageMarks;

    public decimal CalculateAveragemarks()
    {
        decimal sum = 0;
        foreach (decimal num in marks)
        {
            sum += num;
        }
        AverageMarks = sum / marks.Length;
        return AverageMarks;
    }

    //used switch expression
    public string CalculateGrade(decimal marks)
    {
        return marks switch
        {
            > 90 => "A",
            > 80 => "B",
            > 70 => "C",
            <= 70 => "D"
        };
    }

    public decimal MinMarks()
    {
        decimal min = marks[0];

        foreach (decimal mark in marks)
        {
            if (mark < min)
                min = mark;
        }
        return min;
    }

    public decimal MaxMarks()
    {
        decimal max = marks[0];

        foreach (decimal mark in marks)
        {
            if (mark > max)
                max = mark;
        }
        return max;
    }
}
