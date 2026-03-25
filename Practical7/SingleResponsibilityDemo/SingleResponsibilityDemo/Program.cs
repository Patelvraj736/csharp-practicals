using SingleResponsibilityDemo.Features;
using SingleResponsibilityDemo.Models;
using SingleResponsibilityDemo.Services;

namespace SingleResponsibilityDemo
{
    public class Program
    {
        static void Main()
        {
            Student student = new Student
            {
                Name = "vraj"
            };
            student.CourseEnroll("Maths");
            student.CourseEnroll("English");
            student.AssignGrade("Maths", 50);
            student.AssignGrade("English", 90);

            GpaCalculator gpa = new GpaCalculator();
            Transcript transcript = new Transcript(gpa);
            transcript.PrintTrans(vraj);
        }
    }
}
