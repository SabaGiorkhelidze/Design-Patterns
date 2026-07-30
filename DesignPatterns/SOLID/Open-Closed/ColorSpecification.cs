using DesignPatterns.SOLID.Open_Closed.Interfaces;

namespace DesignPatterns.SOLID.Open_Closed
{
    public class ColorSpecification : ISpecification<Product>
    {
        private Color color;
        public ColorSpecification(Color color)
        {
            this.color = color;
        }

        public bool isSatisfied(Product p)
        {
            return p.color == color;
        }
    }
}
