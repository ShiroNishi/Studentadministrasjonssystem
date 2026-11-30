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
            Console.WriteLine("Student informasjon:");
            Console.WriteLine($"Navn: {Name}");
            Console.WriteLine($"Alder: {Age}");
            Console.WriteLine($"Studieprogam: {StudyProgram}");
            Console.WriteLine($"ID: {StudentID}");
        }

    }
}
