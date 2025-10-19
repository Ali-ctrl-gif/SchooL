using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchooL
{
    public class Student
    {
        private List<Course> EnrolledCourses { get; set; }

        public IReadOnlyList<Course> Courses => EnrolledCourses;

        public string StudentName { get; set; }
        public Guid StudentId { get; set; }

        public Student(string StudentName)
        {
            this.StudentName = StudentName;
            StudentId  = Guid.NewGuid();
            //List<Course> EnrolledCourses = new List<Course>(); error
            EnrolledCourses = new List<Course>();
        }
        public void Enroll(Course course)
        {
            EnrolledCourses.Add(course);
        }
        public void ShowCourses()
        {
            foreach (var course in EnrolledCourses)
            {
                Console.WriteLine($"{course.CourseName}  |  Credits: {course.Credits}");
            }
        }
    }
}
