using System;
using System.Collections.Generic;

namespace ELearningPlatform
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Course> courses = new List<Course>();

            courses.Add(new ProgrammingCourse(
                101,
                "C# Fundamentals",
                40,
                5000,
                "C#"));

            courses.Add(new ProgrammingCourse(
                102,
                "Java Programming",
                45,
                6000,
                "Java"));

            courses.Add(new LanguageCourse(
                201,
                "English Speaking",
                30,
                3500,
                "English"));

            courses.Add(new LanguageCourse(
                202,
                "French Basics",
                35,
                4000,
                "French"));

            courses.Add(new DesignCourse(
                301,
                "Graphic Design",
                50,
                7000,
                "Adobe Photoshop"));

            courses.Add(new DesignCourse(
                302,
                "UI/UX Design",
                55,
                8000,
                "Figma"));

            foreach (Course course in courses)
            {
                course.DisplayCourseDetails();
                Console.WriteLine("----------------------------");
            }

            Console.ReadLine();
        }
    }
}