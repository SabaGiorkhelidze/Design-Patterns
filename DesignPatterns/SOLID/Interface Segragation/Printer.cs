using DesignPatterns.SOLID.Interface_Segregation.Interfaces;
using System;

namespace DesignPatterns.SOLID.Interface_Segregation
{
    public class Printer : IPrinter
    {
        public void Print(Document document)
        {
            Console.WriteLine($"Printing {document.Name}");
        }
    }
}
