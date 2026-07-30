namespace DesignPatterns.SOLID.Interface_Segregation
{
    public class Document
    {
        public string Name { get; set; }

        public Document(string name)
        {
            Name = name;
        }
    }
}
