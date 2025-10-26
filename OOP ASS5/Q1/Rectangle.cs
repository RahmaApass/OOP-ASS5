using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_ASS5.Q1
{
    internal class Rectangle : IRectangle
    {
        public int Height { get ; set; }
        public int Width { get ; set ; }
        public int Area { get; set; }

        public void DisplayShapeInfo()
        {
            Console.WriteLine("The shape is Rectangle ");
        }
    }
}
