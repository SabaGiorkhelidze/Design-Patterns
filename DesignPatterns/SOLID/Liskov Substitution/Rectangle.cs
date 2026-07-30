using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesignPatterns.SOLID.Liskov_Substitution
{
    public class Rectangle
    {
        public int width, height;
        static public int Area(Rectangle r) => r.width * r.height;
        public Rectangle(int width, int height)
        {
            this.width = width;
            this.height = height;
        }



    }
}
