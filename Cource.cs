using System;

namespace ELearningPlatform
{
    public class Course
    {
        public int CourseID { get; set; }
        public string CourseTitle { get; set; }
        public int Duration { get; set; }
        public double CourseFee { get; set; }

        public Course(int courseID, string courseTitle, int duration, double courseFee)
        {
            CourseID = courseID;
            CourseTitle = courseTitle;
            Duration = duration;
            CourseFee = courseFee;
        }

        public virtual void DisplayCourseDetails()
        {
            Console.WriteLine($"Course ID: {CourseID}");
            Console.WriteLine($"Course Title: {CourseTitle}");
            Console.WriteLine($"Duration: {Duration} Hours");
            Console.WriteLine($"Course Fee: ₹{CourseFee}");
        }
    }
}
