using System;

namespace AdmissionManagement
{
    public class Student
    {
        private int studentId;
        private string fullName;
        private string course;
        private bool isAdmitted;

        public Student(int id, string name, string enrolledCourse)
        {
            studentId = id;
            fullName = name;
            course = enrolledCourse;
            isAdmitted = true;
        }

        public void DisplayStudentDetails()
        {
            Console.WriteLine("--- Admission Record ---");
            Console.WriteLine($"Student ID : {studentId}");
            Console.WriteLine($"Name       : {fullName}");
            Console.WriteLine($"Course     : {course}");
            Console.WriteLine($"Status     : {(isAdmitted ? "Confirmed" : "Pending")}");
            Console.WriteLine("------------------------\n");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Admission Management Module\n");

            Student student1 = new Student(201, "Sakshi Sharma", "Computer Engineering");
            Student student2 = new Student(202, "Priya Patel", "Computer Engineering");

            student1.DisplayStudentDetails();
            student2.DisplayStudentDetails();

            Console.WriteLine("Admissions processed successfully. Press any key to exit...");
            Console.ReadKey();
        }
    }
}