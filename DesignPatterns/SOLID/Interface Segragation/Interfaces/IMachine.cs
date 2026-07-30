namespace DesignPatterns.SOLID.Interface_Segregation.Interfaces
{
    // wrong
    public interface IMachine
    {
        void Print(Document document);
        void Scan(Document document);
        void Fax(Document document);
    }
}
