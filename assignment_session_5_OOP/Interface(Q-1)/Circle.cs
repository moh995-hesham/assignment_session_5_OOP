using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_5_OOP.Interface_Q_1_
{
    internal class Circle : IShape

    {
        public double Area { get ; set ; }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"The Shape = Circle ") ;
            Console.WriteLine($" Area= 3.14 *r*r\n(r =Radius)\n Area={Area}");
        }
        public Circle()
        {
            
        }
        public Circle(double r)
        {
            Area=r*r*Math.PI;

        }
    }
}
