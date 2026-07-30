using DesignPatterns.SOLID.Interface_Segregation.Interfaces;

namespace DesignPatterns.SOLID.Interface_Segregation
{
    public class MultiFunctionMachine : IPrinter, IScanner, IFax
    {
        private readonly IPrinter printer;
        private readonly IScanner scanner;
        private readonly IFax fax;

        public MultiFunctionMachine(IPrinter printer, IScanner scanner, IFax fax)
        {
            this.printer = printer;
            this.scanner = scanner;
            this.fax = fax;
        }

        public void Print(Document document) => printer.Print(document);
        public void Scan(Document document) => scanner.Scan(document);
        public void Fax(Document document) => fax.Fax(document);
    }
}
