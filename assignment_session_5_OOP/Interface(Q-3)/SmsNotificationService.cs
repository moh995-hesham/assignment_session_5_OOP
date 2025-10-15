using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_5_OOP.Interface_Q_3_
{
    internal class SmsNotificationService : INotificationService
    {
        public void SendNotification(string x, string message)
        {
            Console.WriteLine($"\t \t \t {x}");
            // Console.WriteLine( $" You have a new notification. Please check your account for details");
            Console.WriteLine($"{message}");
        }
    }
}
