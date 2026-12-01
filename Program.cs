using Studentadministrasjonssystem;

List<Student> students = new List<Student>
{
    new Student("Makoto", 20, "Litteratur", 1),
    new Student("Chihiro", 19, "Programering", 2),
    new Student("Byakuya", 21, "Økonomi og finans", 3),
};

List<Subject> subjects = new List<Subject>
{
    new Subject("Økonomi", 101, 30),
    new Subject("JavaScript", 102, 25),
    new Subject("Fremmedspråk", 103, 15),
};

List<Grade> grades = new List<Grade>
{
    new Grade(1, 103, "B"),
    new Grade(2, 102, "A+"),
    new Grade(3, 101, "A"),
};

