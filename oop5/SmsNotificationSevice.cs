using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop5
{
    internal class SmsNotificationSevice : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"sms sent to {recipient} to {message}");

        }
    }
}
