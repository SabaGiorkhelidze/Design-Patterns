using System.Collections.Generic;

namespace DesignPatterns.SOLID.Open_Closed.Interfaces
{
    public interface IFilter<T>
    {
        IEnumerable<T> filter(IEnumerable<T> items, ISpecification<T> spec);
    }
}