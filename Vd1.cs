import java.util.*;

class Student {
    String id;
    String name;
    int age;
    double gpa;

    public Student(String id, String name, int age, double gpa) {
        this.id = id;
        this.name = name;
        this.age = age;
        this.gpa = gpa;
    }
}

class Teacher {
    String id;
    String name;
    String major;

    public Teacher(String id, String name, String major) {
        this.id = id;
        this.name = name;
        this.major = major;
    }
}

class Course {
    String id;
    String name;
    int credits;

    public Course(String id, String name, int credits) {
        this.id = id;
        this.name = name;
        this.credits = credits;
    }
}

class Enrollment {
    String studentId;
    String courseId;

    public Enrollment(String studentId, String courseId) {
        this.studentId = studentId;
        this.courseId = courseId;
    }
}

class Grade {
    String studentId;
    String courseId;
    double value;

    public Grade(String studentId, String courseId, double value) {
        this.studentId = studentId;
        this.courseId = courseId;
        this.value = value;
    }
}

class StudentService {
    List<Student> students = new ArrayList<>();

    public void addStudent(Student s) {
        students.add(s);
    }

    public void removeStudent(String id) {
        students.removeIf(s -> s.id.equals(id));
    }

    public void updateStudent(String id, String name, int age, double gpa) {
        for (Student s : students) {
            if (s.id.equals(id)) {
                s.name = name;
                s.age = age;
                s.gpa = gpa;
                break;
            }
        }
    }

    public void displayAll() {
        for (Student s : students) {
            System.out.println("ID:" + s.id + " Name:" + s.name + " Age:" + s.age + " GPA:" + s.gpa);
        }
    }

    public void findByName(String name) {
        for (Student s : students) {
            if (s.name.equals(name)) {
                System.out.println("Tim thay: ID:" + s.id + " Name:" + s.name + " Age:" + s.age + " GPA:" + s.gpa);
            }
        }
    }

    public void displayGPAOver(double threshold) {
        for (Student s : students) {
            if (s.gpa > threshold) {
                System.out.println("Sinh vien gioi: ID:" + s.id + " Name:" + s.name + " Age:" + s.age + " GPA:" + s.gpa);
            }
        }
    }

    public void sortByName() {
        students.sort(Comparator.comparing(s -> s.name));
        System.out.println("Da sap xep theo ten.");
    }

    public void sortByGPA() {
        students.sort((a, b) -> Double.compare(b.gpa, a.gpa));
        System.out.println("Da sap xep theo GPA.");
    }
}

class TeacherService {
    List<Teacher> teachers = new ArrayList<>();

    public void addTeacher(Teacher t) {
        teachers.add(t);
    }

    public void removeTeacher(String id) {
        teachers.removeIf(t -> t.id.equals(id));
    }

    public void updateTeacher(String id, String name, String major) {
        for (Teacher t : teachers) {
            if (t.id.equals(id)) {
                t.name = name;
                t.major = major;
                break;
            }
        }
    }

    public void displayAll() {
        for (Teacher t : teachers) {
            System.out.println("ID:" + t.id + " Name:" + t.name + " Major:" + t.major);
        }
    }
}

class CourseService {
    List<Course> courses = new ArrayList<>();

    public void addCourse(Course c) {
        courses.add(c);
    }

    public void removeCourse(String id) {
        courses.removeIf(c -> c.id.equals(id));
    }

    public void updateCourse(String id, String name, int credits) {
        for (Course c : courses) {
            if (c.id.equals(id)) {
                c.name = name;
                c.credits = credits;
                break;
            }
        }
    }

    public void displayAll() {
        for (Course c : courses) {
            System.out.println("ID:" + c.id + " Name:" + c.name + " TinChi:" + c.credits);
        }
    }
}

class EnrollmentService {
    List<Enrollment> enrollments = new ArrayList<>();

    public void addEnrollment(Enrollment e) {
        enrollments.add(e);
    }

    public void removeEnrollment(String studentId, String courseId) {
        enrollments.removeIf(e -> e.studentId.equals(studentId) && e.courseId.equals(courseId));
    }

    public void displayAll() {
        for (Enrollment e : enrollments) {
            System.out.println("SV: " + e.studentId + " dang ky MH: " + e.courseId);
        }
    }
}

class GradeService {
    List<Grade> grades = new ArrayList<>();

    public void addGrade(Grade g) {
        grades.add(g);
    }

    public void updateGrade(String studentId, String courseId, double value) {
        for (Grade g : grades) {
            if (g.studentId.equals(studentId) && g.courseId.equals(courseId)) {
                g.value = value;
                break;
            }
        }
    }

    public void displayAll() {
        for (Grade g : grades) {
            System.out.println("SV:" + g.studentId + " MH:" + g.courseId + " Diem:" + g.value);
        }
    }
}

public class SchoolProgram {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        StudentService studentService = new StudentService();
        TeacherService teacherService = new TeacherService();
        CourseService courseService = new CourseService();
        EnrollmentService enrollmentService = new EnrollmentService();
        GradeService gradeService = new GradeService();

        int menu = 0;
        while (menu != 99) {
            System.out.println("============= MENU CHINH =============");
            System.out.println("1. Quan ly Sinh vien");
            System.out.println("2. Quan ly Giao vien");
            System.out.println("3. Quan ly Mon hoc");
            System.out.println("4. Quan ly Dang ky hoc");
            System.out.println("5. Quan ly Diem");
            System.out.println("6. Bao cao tong hop");
            System.out.println("99. Thoat");
            System.out.print("Nhap lua chon: ");
            menu = sc.nextInt(); sc.nextLine();

            switch (menu) {
                case 1:
                    int smenu = 0;
                    while (smenu != 9) {
                        System.out.println("--- QUAN LY SINH VIEN ---");
                        System.out.println("1. Them SV");
                        System.out.println("2. Xoa SV");
                        System.out.println("3. Cap nhat SV");
                        System.out.println("4. Hien thi tat ca SV");
                        System.out.println("5. Tim SV theo ten");
                        System.out.println("6. Tim SV GPA > 8");
                        System.out.println("7. Sap xep theo ten");
                        System.out.println("8. Sap xep theo GPA");
                        System.out.println("9. Quay lai");
                        smenu = sc.nextInt(); sc.nextLine();

                        switch (smenu) {
                            case 1:
                                System.out.print("Nhap id: ");
                                String id = sc.nextLine();
                                System.out.print("Nhap ten: ");
                                String name = sc.nextLine();
                                System.out.print("Nhap tuoi: ");
                                int age = sc.nextInt(); sc.nextLine();
                                System.out.print("Nhap GPA: ");
                                double gpa = sc.nextDouble(); sc.nextLine();
                                studentService.addStudent(new Student(id, name, age, gpa));
                                break;
                            case 2:
                                System.out.print("Nhap id can xoa: ");
                                id = sc.nextLine();
                                studentService.removeStudent(id);
                                break;
                            case 3:
                                System.out.print("Nhap id can cap nhat: ");
                                id = sc.nextLine();
                                System.out.print("Nhap ten moi: ");
                                name = sc.nextLine();
                                System.out.print("Nhap tuoi moi: ");
                                age = sc.nextInt(); sc.nextLine();
                                System.out.print("Nhap GPA moi: ");
                                gpa = sc.nextDouble(); sc.nextLine();
                                studentService.updateStudent(id, name, age, gpa);
                                break;
                            case 4:
                                studentService.displayAll();
                                break;
                            case 5:
                                System.out.print("Nhap ten: ");
                                name = sc.nextLine();
                                studentService.findByName(name);
                                break;
                            case 6:
                                studentService.displayGPAOver(8.0);
                                break;
                            case 7:
                                studentService.sortByName();
                                break;
                            case 8:
                                studentService.sortByGPA();
                                break;
                        }
                    }
                    break;
                case 2:
                    int tmenu = 0;
                    while (tmenu != 9) {
                        System.out.println("--- QUAN LY GIAO VIEN ---");
                        System.out.println("1. Them GV");
                        System.out.println("2. Xoa GV");
                        System.out.println("3. Cap nhat GV");
                        System.out.println("4. Hien thi GV");
                        System.out.println("9. Quay lai");
                        tmenu = sc.nextInt(); sc.nextLine();

                        switch (tmenu) {
                            case 1:
                                System.out.print("Nhap id GV: ");
                                String id = sc.nextLine();
                                System.out.print("Nhap ten GV: ");
                                String name = sc.nextLine();
                                System.out.print("Nhap chuyen mon: ");
                                String major = sc.nextLine();
                                teacherService.addTeacher(new Teacher(id, name, major));
                                break;
                            case 2:
                                System.out.print("Nhap id GV can xoa: ");
                                id = sc.nextLine();
                                teacherService.removeTeacher(id);
                                break;
                            case 3:
                                System.out.print("Nhap id GV cap nhat: ");
                                id = sc.nextLine();
                                System.out.print("Nhap ten moi: ");
                                name = sc.nextLine();
                                System.out.print("Nhap chuyen mon moi: ");
                                major = sc.nextLine();
                                teacherService.updateTeacher(id, name, major);
                                break;
                            case 4:
                                teacherService.displayAll();
                                break;
                        }
                    }
                    break;
                case 3:
                    int cmenu = 0;
                    while (cmenu != 9) {
                        System.out.println("--- QUAN LY MON HOC ---");
                        System.out.println("1. Them MH");
                        System.out.println("2. Xoa MH");
                        System.out.println("3. Cap nhat MH");
                        System.out.println("4. Hien thi MH");
                        System.out.println("9. Quay lai");
                        cmenu = sc.nextInt(); sc.nextLine();

                        switch (cmenu) {
                            case 1:
                                System.out.print("Nhap id MH: ");
                                String id = sc.nextLine();
                                System.out.print("Nhap ten MH: ");
                                String name = sc.nextLine();
                                System.out.print("Nhap so tin chi: ");
                                int credits = sc.nextInt(); sc.nextLine();
                                courseService.addCourse(new Course(id, name, credits));
                                break;
                            case 2:
                                System.out.print("Nhap id MH can xoa: ");
                                id = sc.nextLine();
                                courseService.removeCourse(id);
                                break;
                            case 3:
                                System.out.print("Nhap id MH cap nhat: ");
                                id = sc.nextLine();
                                System.out.print("Nhap ten moi: ");
                                name = sc.nextLine();
                                System.out.print("Nhap tin chi moi: ");
                                credits = sc.nextInt(); sc.nextLine();
                                courseService.updateCourse(id, name, credits);
                                break;
                            case 4:
                                courseService.displayAll();
                                break;
                        }
                    }
                    break;
                case 4:
                    int emenu = 0;
                    while (emenu != 9) {
                        System.out.println("--- QUAN LY DANG KY HOC ---");
                        System.out.println("1. Dang ky mon hoc");
                        System.out.println("2. Huy dang ky");
                        System.out.println("3. Xem tat ca dang ky");
                        System.out.println("9. Quay lai");
                        emenu = sc.nextInt(); sc.nextLine();

                        switch (emenu) {
                            case 1:
                                System.out.print("Nhap id SV: ");
                                String sid = sc.nextLine();
                                System.out.print("Nhap id MH: ");
                                String cid = sc.nextLine();
                                enrollmentService.addEnrollment(new Enrollment(sid, cid));
                                break;
                            case 2:
                                System.out.print("Nhap id SV: ");
                                sid = sc.nextLine();
                                System.out.print("Nhap id MH: ");
                                cid = sc.nextLine();
                                enrollmentService.removeEnrollment(sid, cid);
                                break;
                            case 3:
                                enrollmentService.displayAll();
                                break;
                        }
                    }
                    break;
                case 5:
                    int gmenu = 0;
                    while (gmenu != 9) {
                        System.out.println("--- QUAN LY DIEM ---");
                        System.out.println("1. Nhap diem");
                        System.out.println("2. Cap nhat diem");
                        System.out.println("3. Hien thi diem");
                        System.out.println("9. Quay lai");
                        gmenu = sc.nextInt(); sc.nextLine();

                        switch (gmenu) {
                            case 1:
                                System.out.print("Nhap id SV: ");
                                String sid = sc.nextLine();
                                System.out.print("Nhap id MH: ");
                                String cid = sc.nextLine();
                                System.out.print("Nhap diem: ");
                                double d = sc.nextDouble(); sc.nextLine();
                                gradeService.addGrade(new Grade(sid, cid, d));
                                break;
                            case 2:
                                System.out.print("Nhap id SV: ");
                                sid = sc.nextLine();
                                System.out.print("Nhap id MH: ");
                                cid = sc.nextLine();
                                System.out.print("Nhap diem moi: ");
                                d = sc.nextDouble(); sc.nextLine();
                                gradeService.updateGrade(sid, cid, d);
                                break;
                            case 3:
                                gradeService.displayAll();
                                break;
                        }
                    }
                    break;
                case 6:
                    System.out.println("=== BAO CAO ===");
                    for (Student s : studentService.students) {
                        System.out.println("Sinh vien: " + s.name);
                        for (Enrollment e : enrollmentService.enrollments) {
                            if (e.studentId.equals(s.id)) {
                                for (Course c : courseService.courses) {
                                    if (c.id.equals(e.courseId)) {
                                        System.out.print(" - Mon hoc: " + c.name);
                                        for (Grade g : gradeService.grades) {
                                            if (g.studentId.equals(s.id) && g.courseId.equals(c.id)) {
                                                System.out.print(" | Diem: " + g.value);
                                            }
                                        }
                                        System.out.println();
                                    }
                                }
                            }
                        }
                    }
                    break;
            }
        }
    }
}