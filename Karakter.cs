using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;

namespace Studentadministrasjonssystem
{
    internal class Karakter
    {
        public int Student; //Ref to StudentID
        public int Subject; //Ref to Subject Code
        public int Value;

        public void PrintInfo()
        {
            Console.WriteLine("Karakter informasjon:");
            Console.WriteLine($"Student navn: {Student}");
            Console.WriteLine($"Fag: {Subject}");
            Console.WriteLine($"Karakterverdi: {Value}");
        }
    }
}
