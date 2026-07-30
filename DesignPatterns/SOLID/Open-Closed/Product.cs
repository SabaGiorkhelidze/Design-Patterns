using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.SOLID.Open_Closed
{
    public enum Color
    {
        Red, Green, Blue
    }

    public enum Size
    {
        small, medium, large
    }
    public class Product
    {
        public string name;
        public Color color;
        public Size size;

        public Product(string name, Color color, Size size)
        {
            if (name == null) throw new ArgumentNullException(paramName: nameof(name));
            this.name = name;
            this.color = color;
            this.size = size;
        }
    }
}
