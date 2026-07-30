using DesignPatterns.SOLID.Dependency_Inversion.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace DesignPatterns.SOLID.Dependency_Inversion
{

    public class Relationships : IRelationshipBrowser
    {
        private readonly List<(Person Parent, Relationship Type, Person Child)> relations = new List<(Person, Relationship, Person)>();

        public List<(Person Parent, Relationship Type, Person Child)> Relations => relations;

        public void AddParentAndChild(Person parent, Person child)
        {
            relations.Add((parent, Relationship.Parent, child));
            relations.Add((child, Relationship.Child, parent));
        }

        public IEnumerable<Person> FindAllChildrenOf(string name)
        {
            return relations
                .Where(r => r.Parent.Name == name && r.Type == Relationship.Parent)
                .Select(r => r.Child);
        }
    }
}
