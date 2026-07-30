using DesignPatterns.SOLID.Interface_Segregation.Interfaces;
using System;

namespace DesignPatterns.SOLID.Interface_Segregation
{
    public class Scanner : IScanner
    {
        public void Scan(Document document)
        {
            Console.WriteLine($"Scanning {document.Name}");
        }
    }
}
