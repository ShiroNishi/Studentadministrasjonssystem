using System;
using System.Collections.Generic;
using System.Text;

namespace Studentadministrasjonssystem
{
    internal class Subject
    {
        public string Name;
        public int Code;
        public int Points;
        public Subject(string name, int code, int points)
        {
            Name = name;
            Code = code;
            Points = points;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Fag informasjon:");
            Console.WriteLine($"Navn: {Name}");
            Console.WriteLine($"Fagkode: {Code}");
            Console.WriteLine($"Studiepoeng: {Points}\n");
        }

    }
}
