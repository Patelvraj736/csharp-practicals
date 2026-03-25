using SingleResponsibilityDemo.Features;
using SingleResponsibilityDemo.Models;
using SingleResponsibilityDemo.Services;

namespace SingleResponsibilityDemo
{
    public class Program
    {
        static void Main()
        {
            Student vraj = new Student
            {
                Name = "vraj"
            };
            vraj.CourseEnroll("Maths");
            vraj.CourseEnroll("English");
            vraj.AssignGrade("Maths", 50);
            vraj.AssignGrade("English", 90);

            GpaCalculator gpa = new GpaCalculator();
            Transcript transcript = new Transcript(gpa);
            transcript.PrintTrans(vraj);
        }
    }
}
