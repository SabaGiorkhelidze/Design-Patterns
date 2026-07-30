namespace DesignPatterns.SOLID.Liskov_Substitution
{
    public class Square : Rectangle
    {
        public override int Width
        {
            get => base.Width;
            set
            {
                base.Width = value;
                base.Height = value;
            }
        }

        public override int Height
        {
            get => base.Height;
            set
            {
                base.Height = value;
                base.Width = value;
            }
        }

        public Square() { }

        public Square(int size) : base(size, size) { }
    }
}
