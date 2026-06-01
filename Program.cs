using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolManagement

{
    class Student(int studentId, string name, int age)
    {
        public int StudentId = studentId;
        public string Name = name;
        public int Age = age;
        public List<Course> courses = new List<Course>();
        public bool Enroll(Course course)
        {
            if (course == null)
                return false;

            if (courses.Contains(course))
                return false;

            courses.Add(course);
            return true;
        }

        public string PrintDetails()
        {
            string courseNames = courses.Count == 0
                ? "No Courses"
                : string.Join(", ", courses.Select(c => c.Title));

            return $"ID: {StudentId} | Name: {Name} | Age: {Age} | Courses: {courseNames}";
        }

    }

    class Instructor(int InstructorId, string Name, string Specialization)
    {
        public int InstructorId = InstructorId;
        public string Name = Name;
        public string Specialization = Specialization;
        public string PrintDetails()
        {
            return $"ID: {InstructorId} | Name: {Name} | Specialization: {Specialization}";
        }
    }

    class Course(int CourseId, string Title, Instructor instructor)
    {

        public int CourseId = CourseId;
        public string Title = Title;
        public Instructor instructor = instructor;
        public string PrintDetails()
        {
            return $"ID: {CourseId} | Title: {Title} | Instructor: {instructor?.Name}";
        }
    }

    class SchoolStudentManager
    {
        public List<Student> students = new List<Student>();
        public List<Instructor> instructors = new List<Instructor>();
        public List<Course> courses = new List<Course>();

        public bool AddStudent(Student student)
        {
            if (student == null) return false;
            students.Add(student);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (instructor == null) return false;
            instructors.Add(instructor);
            return true;
        }

        public bool AddCourse(Course course)
        {
            if (course == null) return false;
            courses.Add(course);
            return true;
        }

        public Student FindStudent(int id)
        {
            return students.FirstOrDefault(s => s.StudentId == id);
        }

        public Course FindCourse(int id)
        {
            return courses.FirstOrDefault(c => c.CourseId == id);
        }

        public Instructor FindInstructor(int id)
        {
            return instructors.FirstOrDefault(i => i.InstructorId == id);
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);

            if (student == null || course == null)
                return false;

            return student.Enroll(course);
        }
        static void Main(string[] args)
        {
            SchoolStudentManager manager = new SchoolStudentManager();

            string choice;

            do
            {
                Console.WriteLine("\n1- Add Student");
                Console.WriteLine("2- Add Instructor");
                Console.WriteLine("3- Add Course");
                Console.WriteLine("4- Enroll Student");
                Console.WriteLine("5- Show Students");
                Console.WriteLine("6- Show Courses");
                Console.WriteLine("7- Show Instructors");
                Console.WriteLine("8- Exit");

                Console.Write("Choice: ");
                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Id: ");
                        int sid = int.Parse(Console.ReadLine());
                        Console.Write("Name: ");
                        string sname = Console.ReadLine();
                        Console.Write("Age: ");
                        int sage = int.Parse(Console.ReadLine());

                        manager.AddStudent(new Student(sid, sname, sage));
                        break;

                    case "2":
                        Console.Write("Id: ");
                        int iid = int.Parse(Console.ReadLine());
                        Console.Write("Name: ");
                        string iname = Console.ReadLine();
                        Console.Write("Spec: ");
                        string spec = Console.ReadLine();

                        manager.AddInstructor(new Instructor(iid, iname, spec));
                        break;

                    case "3":
                        Console.Write("Id: ");
                        int cid = int.Parse(Console.ReadLine());
                        Console.Write("Title: ");
                        string title = Console.ReadLine();
                        Console.Write("Instructor Id: ");
                        int insId = int.Parse(Console.ReadLine());

                        Instructor ins = manager.FindInstructor(insId);

                        if (ins != null)
                            manager.AddCourse(new Course(cid, title, ins));

                        break;

                    case "4":
                        Console.Write("Student Id: ");
                        int stId = int.Parse(Console.ReadLine());
                        Console.Write("Course Id: ");
                        int coId = int.Parse(Console.ReadLine());

                        manager.EnrollStudentInCourse(stId, coId);
                        break;

                    case "5":
                        foreach (var s in manager.students)
                            Console.WriteLine(s.PrintDetails());
                        break;

                    case "6":
                        foreach (var c in manager.courses)
                            Console.WriteLine(c.PrintDetails());
                        break;

                    case "7":
                        foreach (var i in manager.instructors)
                            Console.WriteLine(i.PrintDetails());
                        break;
                }

            } while (choice != "8");
        }

    }
}