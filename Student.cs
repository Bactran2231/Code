using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student2
{
        public class Student
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public double Marks { get; set; }

            // Automatically calculates rank based on marks
            public string Rank => DetermineRank(Marks);

            public Student(string id, string name, double marks)
            {
                Id = id;
                Name = name;
                Marks = marks;
            }

            private string DetermineRank(double marks)
            {
                if (marks >= 0 && marks < 5.0) return "Fail";
                if (marks >= 5.0 && marks < 6.5) return "Medium";
                if (marks >= 6.5 && marks < 7.5) return "Good";
                if (marks >= 7.5 && marks < 9.0) return "Very Good";
                if (marks >= 9.0 && marks <= 10.0) return "Excellent";
                return "Invalid Data";
            }

            public override string ToString()
            {
                return $"ID: {Id} | Name: {Name} | Marks: {Marks} | Rank: {Rank}";
            }
        }

        public class StudentManager
        {
            private List<Student> students = new List<Student>();

            // Add Algorithm
            public void AddStudent(Student student)
            {
                students.Add(student);
                Console.WriteLine("Student added successfully.");
            }

            // Sort Algorithm: Bubble Sort (Basic) or Quick Sort (Complex) by Marks
            public void SortByMarksDescending()
            {
                students.Sort((s1, s2) => s2.Marks.CompareTo(s1.Marks));
                Console.WriteLine("Students sorted by marks.");
            }

            // Display Algorithm
            public void DisplayAll()
            {
                foreach (var student in students)
                {
                    Console.WriteLine(student.ToString());
                }
            }
        }
}
