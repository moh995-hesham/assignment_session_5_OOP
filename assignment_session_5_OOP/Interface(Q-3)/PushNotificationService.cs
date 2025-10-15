using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_5_OOP.Interface_Q_3_
{
    internal class PushNotificationService : INotificationService
    {
        public void SendNotification(string x, string message)
        {
            Console.WriteLine($"Good morning{x}");
            Console.WriteLine(message);
            //Console.WriteLine("New notification! Check your account for the latest update");
        }
    }
}
