using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;

namespace Studentadministrasjonssystem
{
    internal class Grade
    {
        public Student Student; //Ref to StudentID
        public Subject Subject; //Ref to Subject Code
        public string Value; //Karakterverdi

        public Grade(Student student, Subject subject, string value)
        {
            Student = student;
            Subject = subject;
            Value = value;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Karakter informasjon:");
            Console.WriteLine($"Student navn: {Student.Name}");

            foreach (Subject subject in subjects)
            {
                Console.WriteLine($"Fag: {Subject.Name}");
                Console.WriteLine($"Karakterverdi: {Value}\n");
            }
        }
    }
}
