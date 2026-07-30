using System;
using System.Linq;

namespace DesignPatterns.SOLID.Dependency_Inversion
{
    public class BadResearch
    {
        public BadResearch(Relationships relationships, string name)
        {
            foreach (var child in relationships.Relations
                .Where(r => r.Parent.Name == name && r.Type == Relationship.Parent)
                .Select(r => r.Child))
            {
                Console.WriteLine($"{name} has a child called {child.Name}");
            }
        }
    }
}
