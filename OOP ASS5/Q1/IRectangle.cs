using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_ASS5.Q1
{
    internal interface IRectangle : IShape
    {
        public int Height { get; set; }
        public int Width { get; set; }
    }
}
