using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_5_OOP.Interface_Q_3_
{
    internal class EmailNotificationService : INotificationService
    {
        public void SendNotification(string x, string message)
        {
            Console.WriteLine($",Dear :{x}");
            Console.WriteLine($"{message}");
            Console.WriteLine("\t \t \t \t \tBest Regards \n \t \t \t \t \t,Mohamed ");
        }
    }
}
