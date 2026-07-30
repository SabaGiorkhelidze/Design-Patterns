using System.Collections.Generic;

namespace DesignPatterns.SOLID.Dependency_Inversion.Interfaces
{
    public interface IRelationshipBrowser
    {
        IEnumerable<Person> FindAllChildrenOf(string name);
    }
}
