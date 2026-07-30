using DesignPatterns.SOLID.Interface_Segregation.Interfaces;
using System;

namespace DesignPatterns.SOLID.Interface_Segregation
{
    // implement Scan and Fax from IMachine - not needed
    
    public class OldFashionedPrinter : IMachine
    {
        public void Print(Document document)
        {
            Console.WriteLine($"Printing {document.Name}");
        }

        public void Scan(Document document)
        {
            throw new NotSupportedException();
        }

        public void Fax(Document document)
        {
            throw new NotSupportedException();
        }
    }
}
