using DesignPatterns.SOLID.Dependency_Inversion.Interfaces;
using System;

namespace DesignPatterns.SOLID.Dependency_Inversion
{
    public class Research
    {
        public Research(IRelationshipBrowser browser, string name)
        {
            foreach (var child in browser.FindAllChildrenOf(name))
            {
                Console.WriteLine($"{name} has a child called {child.Name}");
            }
        }
    }
}
