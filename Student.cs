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

        public void PrintInfo()
        {
            Console.WriteLine("Student Information:");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"Study Program: {StudyProgram}");
            Console.WriteLine($"ID: {StudentID}");
        }

    }
}
