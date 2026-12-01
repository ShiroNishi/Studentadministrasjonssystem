using System;
using System.Collections.Generic;
using System.Text;

namespace Studentadministrasjonssystem
{
    internal class Student
    {
        public string Name;
        public int Age;
        public string StudyProgram;
        public int StudentID;
        public List<Subject> Subjects;

        public List<Grade> Grades;

        public Student(string name, int age, string studyProgram, int studentID, List<Subject> subjects)
        {
            Name = name;
            Age = age;
            StudyProgram = studyProgram;
            StudentID = studentID;
            Subjects = subjects;
            Grades = new List<Grade>();
        }

        public void PrintInfo()
        {

            Console.WriteLine("Student informasjon:");
            Console.WriteLine($"Navn: {Name}");
            Console.WriteLine($"Alder: {Age}");
            Console.WriteLine($"Studieprogam: {StudyProgram}");
            Console.WriteLine($"ID: {StudentID}\n");
        }

    }
}
