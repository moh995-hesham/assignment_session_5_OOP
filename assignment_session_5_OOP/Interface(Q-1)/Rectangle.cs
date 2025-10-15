using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_5_OOP.Interface_Q_1_
{
    internal class Rectangle : IShape
    {
        public double Area { get ; set ; }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"The Shape = Rectangle" ) ;
            Console.WriteLine($"Area = width * lengh \n Area={Area}");
        }
        public Rectangle()
        {
            
        }
        public Rectangle(double x ,double y)
        {
            Area = x* y;
        }
    }
}
