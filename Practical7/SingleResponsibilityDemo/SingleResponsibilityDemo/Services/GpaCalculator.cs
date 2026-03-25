using SingleResponsibilityDemo.Models;

namespace SingleResponsibilityDemo.Services
{
    public class GpaCalculator
    {
        /// <summary>
        /// GPA calculator
        /// </summary>
        public double CalculateGpa(Student student)
        {
            return student.CoursesAndGrades.Values.Average();
        }
    }
}
