using System;

namespace ELearningPlatform
{
    public class ProgrammingCourse : Course
    {
        public string ProgrammingLanguage { get; set; }

        public ProgrammingCourse(
            int courseID,
            string courseTitle,
            int duration,
            double courseFee,
            string programmingLanguage)
            : base(courseID, courseTitle, duration, courseFee)
        {
            ProgrammingLanguage = programmingLanguage;
        }

        public override void DisplayCourseDetails()
        {
            Console.WriteLine("\nProgramming Course");
            base.DisplayCourseDetails();
            Console.WriteLine($"Programming Language: {ProgrammingLanguage}");
        }
    }
}