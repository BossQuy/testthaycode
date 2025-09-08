using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public double GPA { get; set; }
}

class Teacher
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Major { get; set; }
}

class Course
{
    public string Id { get; set; }
    public string Name { get; set; }
    public int Credits { get; set; }
}

class Enrollment
{
    public string StudentId { get; set; }
    public string CourseId { get; set; }
}

class Grade
{
    public string StudentId { get; set; }
    public string CourseId { get; set; }
    public double Value { get; set; }
}

class StudentService
{
    public List<Student> Students { get; } = new List<Student>();

    public void Add(Student s) => Students.Add(s);

    public void Remove(string id) => Students.RemoveAll(s => s.Id == id);

    public void Update(string id, string name, int age, double gpa)
    {
        var s = Students.FirstOrDefault(x => x.Id == id);
        if (s != null)
        {
            s.Name = name;
            s.Age = age;
            s.GPA = gpa;
        }
    }

    public void DisplayAll()
    {
        foreach (var s in Students)
            Console.WriteLine($"ID:{s.Id} Name:{s.Name} Age:{s.Age} GPA:{s.GPA}");
    }

    public void FindByName(string name)
    {
        foreach (var s in Students.Where(x => x.Name == name))
            Console.WriteLine($"Tim thay: ID:{s.Id} Name:{s.Name} Age:{s.Age} GPA:{s.GPA}");
    }

    public void DisplayGPAOver(double threshold)
    {
        foreach (var s in Students.Where(x => x.GPA > threshold))
            Console.WriteLine($"Sinh vien gioi: ID:{s.Id} Name:{s.Name} Age:{s.Age} GPA:{s.GPA}");
    }

    public void SortByName()
    {
        Students.Sort((a, b) => a.Name.CompareTo(b.Name));
        Console.WriteLine("Da sap xep theo ten.");
    }

    public void SortByGPA()
    {
        Students.Sort((a, b) => b.GPA.CompareTo(a.GPA));
        Console.WriteLine("Da sap xep theo GPA.");
    }
}

// Các service cho Teacher, Course, Enrollment, Grade tương tự như StudentService

class TeacherService
{
    public List<Teacher> Teachers { get; } = new List<Teacher>();

    public void Add(Teacher t) => Teachers.Add(t);
    public void Remove(string id) => Teachers.RemoveAll(t => t.Id == id);
    public void Update(string id, string name, string major)
    {
        var t = Teachers.FirstOrDefault(x => x.Id == id);
        if (t != null)
        {
            t.Name = name;
            t.Major = major;
        }
    }
    public void DisplayAll()
    {
        foreach (var t in Teachers)
            Console.WriteLine($"ID:{t.Id} Name:{t.Name} Major:{t.Major}");
    }
}

class CourseService
{
    public List<Course> Courses { get; } = new List<Course>();

    public void Add(Course c) => Courses.Add(c);
    public void Remove(string id) => Courses.RemoveAll(c => c.Id == id);
    public void Update(string id, string name, int credits)
    {
        var c = Courses.FirstOrDefault(x => x.Id == id);
        if (c != null)
        {
            c.Name = name;
            c.Credits = credits;
        }
    }
    public void DisplayAll()
    {
        foreach (var c in Courses)
            Console.WriteLine($"ID:{c.Id} Name:{c.Name} TinChi:{c.Credits}");
    }
}

class EnrollmentService
{
    public List<Enrollment> Enrollments { get; } = new List<Enrollment>();

    public void Add(Enrollment e) => Enrollments.Add(e);
    public void Remove(string studentId, string courseId) =>
        Enrollments.RemoveAll(e => e.StudentId == studentId && e.CourseId == courseId);

    public void DisplayAll()
    {
        foreach (var e in Enrollments)
            Console.WriteLine($"SV: {e.StudentId} dang ky MH: {e.CourseId}");
    }
}

class GradeService
{
    public List<Grade> Grades { get; } = new List<Grade>();

    public void Add(Grade g) => Grades.Add(g);
    public void Update(string studentId, string courseId, double value)
    {
        var g = Grades.FirstOrDefault(x => x.StudentId == studentId && x.CourseId == courseId);
        if (g != null) g.Value = value;
    }
    public void DisplayAll()
    {
        foreach (var g in Grades)
            Console.WriteLine($"SV:{g.StudentId} MH:{g.CourseId} Diem:{g.Value}");
    }
}

public class SchoolProgram
{
    public static void Main(string[] args)
    {
        var studentService = new StudentService();
        var teacherService = new TeacherService();
        var courseService = new CourseService();
        var enrollmentService = new EnrollmentService();
        var gradeService = new GradeService();

        int menu = 0;
        while (menu != 99)
        {
            Console.WriteLine("============= MENU CHINH =============");
            Console.WriteLine("1. Quan ly Sinh vien");
            Console.WriteLine("2. Quan ly Giao vien");
            Console.WriteLine("3. Quan ly Mon hoc");
            Console.WriteLine("4. Quan ly Dang ky hoc");
            Console.WriteLine("5. Quan ly Diem");
            Console.WriteLine("6. Bao cao tong hop");
            Console.WriteLine("99. Thoat");
            Console.Write("Nhap lua chon: ");
            menu = int.Parse(Console.ReadLine());

            switch (menu)
            {
                case 1:
                    int smenu = 0;
                    while (smenu != 9)
                    {
                        Console.WriteLine("--- QUAN LY SINH VIEN ---");
                        Console.WriteLine("1. Them SV");
                        Console.WriteLine("2. Xoa SV");
                        Console.WriteLine("3. Cap nhat SV");
                        Console.WriteLine("4. Hien thi tat ca SV");
                        Console.WriteLine("5. Tim SV theo ten");
                        Console.WriteLine("6. Tim SV GPA > 8");
                        Console.WriteLine("7. Sap xep theo ten");
                        Console.WriteLine("8. Sap xep theo GPA");
                        Console.WriteLine("9. Quay lai");
                        smenu = int.Parse(Console.ReadLine());

                        switch (smenu)
                        {
                            case 1:
                                Console.Write("Nhap id: ");
                                string id = Console.ReadLine();
                                Console.Write("Nhap ten: ");
                                string name = Console.ReadLine();
                                Console.Write("Nhap tuoi: ");
                                int age = int.Parse(Console.ReadLine());
                                Console.Write("Nhap GPA: ");
                                double gpa = double.Parse(Console.ReadLine());
                                studentService.Add(new Student { Id = id, Name = name, Age = age, GPA = gpa });
                                break;
                            case 2:
                                Console.Write("Nhap id can xoa: ");
                                id = Console.ReadLine();
                                studentService.Remove(id);
                                break;
                            case 3:
                                Console.Write("Nhap id can cap nhat: ");
                                id = Console.ReadLine();
                                Console.Write("Nhap ten moi: ");
                                name = Console.ReadLine();
                                Console.Write("Nhap tuoi moi: ");
                                age = int.Parse(Console.ReadLine());
                                Console.Write("Nhap GPA moi: ");
                                gpa = double.Parse(Console.ReadLine());
                                studentService.Update(id, name, age, gpa);
                                break;
                            case 4:
                                studentService.DisplayAll();
                                break;
                            case 5:
                                Console.Write("Nhap ten: ");
                                name = Console.ReadLine();
                                studentService.FindByName(name);
                                break;
                            case 6:
                                studentService.DisplayGPAOver(8.0);
                                break;
                            case 7:
                                studentService.SortByName();
                                break;
                            case 8:
                                studentService.SortByGPA();
                                break;
                        }
                    }
                    break;
                // Các case 2, 3, 4, 5 tương tự như trên, dùng các service tương ứng
                // Bạn có thể copy lại logic CRUD như trên cho Teacher, Course, Enrollment, Grade
                case 6:
                    Console.WriteLine("=== BAO CAO ===");
                    foreach (var s in studentService.Students)
                    {
                        Console.WriteLine("Sinh vien: " + s.Name);
                        foreach (var e in enrollmentService.Enrollments.Where(x => x.StudentId == s.Id))
                        {
                            var c = courseService.Courses.FirstOrDefault(x => x.Id == e.CourseId);
                            if (c != null)
                            {
                                Console.Write($" - Mon hoc: {c.Name}");
                                var g = gradeService.Grades.FirstOrDefault(x => x.StudentId == s.Id && x.CourseId == c.Id);
                                if (g != null)
                                    Console.Write($" | Diem: {g.Value}");
                                Console.WriteLine();
                            }
                        }
                    }
                    break;
            }
        }
    }
}