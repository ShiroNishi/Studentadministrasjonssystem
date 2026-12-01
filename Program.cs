using Studentadministrasjonssystem;

List<Subject> subjects = new List<Subject>
{
    new Subject("Økonomi", 101, 30),
    new Subject("JavaScript", 102, 25),
    new Subject("Fremmedspråk", 103, 15),
};

List<Student> students = new List<Student>
{
    new Student("Makoto", 20, "Litteratur", 1, new List<Subject> {subjects[2]}),
    new Student("Chihiro", 19, "Programering", 2, new List<Subject> {subjects[1]}),
    new Student("Byakuya", 21, "Økonomi og finans", 3, new List<Subject> {subjects[0]}),
};


List<Grade> grades = new List<Grade>
{
    new Grade(students[0], subjects[2], "B"),
    new Grade(students[1], subjects[1], "A+"),
    new Grade(students[2], subjects[0], "A"),
};

students[0].Grades.Add(grades[0]);

foreach (Grade grade in grades){
    grade.PrintInfo();
}

