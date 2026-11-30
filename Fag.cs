using System;
using System.Collections.Generic;
using System.Text;

namespace Studentadministrasjonssystem
{
    internal class Fag
    {
        public string Name;
        public int Code;
        public int Points;

        public void PrintInfo()
        {
            Console.WriteLine("Fag informasjon:");
            Console.WriteLine($"Navn: {Name}");
            Console.WriteLine($"Fagkode: {Code}");
            Console.WriteLine($"Studiepoeng: {Points}");
        }

    }
}
