using DesignPatterns.SOLID.Liskov_Substitution.Interfaces;

namespace DesignPatterns.SOLID.Liskov_Substitution
{
    // Fix: Rectangle and Square no longer share an inheritance relationship,
    // so neither one has to honor assumptions the other can't keep. Both just
    // satisfy the same IShape contract independently.
    public class RectangleShape : IShape
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public RectangleShape(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public int Area => Width * Height;
    }
}
