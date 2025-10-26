using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_ASS5.Q1
{
    internal interface IShape
    {
        //signature of Area property
        public int Area { get; set; }
        //signature of DisplayShapeInfo method
        public void DisplayShapeInfo();
    }
}
