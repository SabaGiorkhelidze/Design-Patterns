using DesignPatterns.SOLID.Liskov_Substitution.Interfaces;

namespace DesignPatterns.SOLID.Liskov_Substitution
{
    public class SquareShape : IShape
    {
        public int Side { get; set; }

        public SquareShape(int side)
        {
            Side = side;
        }

        public int Area => Side * Side;
    }
}
