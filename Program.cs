using Studentadministrasjonssystem;

List<Subject> subjects = new List<Subject>
{
    new Subject("Økonomi", 101, 30),
    new Subject("Åstedsgransking", 102, 25),
    new Subject("Fremmedspråk", 103, 15),
};

List<Student> students = new List<Student>
{
    new Student("Makoto Naegi", 18, "Literatur", 1),
    new Student("Kyoko Kirigiri", 19, "Kriminaletterforskning", 2),
    new Student("Byakuya Togami", 20, "Økonomi og finans", 3),
};

List<Grade> grades = new List<Grade>
{
    new Grade(1, 103, "B"),
    new Grade(2, 102, "A+"),
    new Grade(3, 101, "A"),
};
