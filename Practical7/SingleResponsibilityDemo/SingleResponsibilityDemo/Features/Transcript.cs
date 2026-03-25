using SingleResponsibilityDemo.Models;
using SingleResponsibilityDemo.Services;

namespace SingleResponsibilityDemo.Features
{
    public class Transcript
    {
        private GpaCalculator gpa;
        public Transcript(GpaCalculator gpa)
        {
            this.gpa = gpa;
        }
        /// <summary>
        /// print transcripts
        /// </summary>
        public void PrintTrans(Student student)
        {
            Console.WriteLine($"{student.Name} transcript");
            foreach (KeyValuePair<string, double> course in student.CoursesAndGrades)
            {
                Console.WriteLine($"{course.Key} : {course.Value}");
            }
            Console.WriteLine($"GPA : {gpa.CalculateGpa(student)}");
        }
    }
}
