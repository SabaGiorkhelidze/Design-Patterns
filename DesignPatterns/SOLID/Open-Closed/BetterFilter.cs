using DesignPatterns.SOLID.Open_Closed.Interfaces;
using System.Collections.Generic;

namespace DesignPatterns.SOLID.Open_Closed
{
    public class BetterFilter : IFilter<Product>
    {
        public IEnumerable<Product> filter(IEnumerable<Product> items, ISpecification<Product> spec)
        {
            foreach(var item in items)
            {
                if (spec.isSatisfied(item)) yield return item;
            }
        }
    }
}