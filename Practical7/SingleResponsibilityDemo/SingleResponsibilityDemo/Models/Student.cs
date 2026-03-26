namespace SingleResponsibilityDemo.Models;

public class Student
{
    public string? Name { get; set; }

    public Dictionary<string, double> CoursesAndGrades = new Dictionary<string, double>();

    /// <summary>
    /// enroll course
    /// </summary>
    /// <param name="courseName"></param>
    public void CourseEnroll(string courseName)
    {
        CoursesAndGrades[courseName] = 0;
    }

    /// <summary>
    /// assigning grades
    /// </summary>
    /// <param name="coursename"></param>
    /// <param name="grade"></param>
    public void AssignGrade(string coursename, double grade)
    {
        if (CoursesAndGrades.Keys.Contains(coursename))
        {
            CoursesAndGrades[coursename] = grade;
        }
    }

}
