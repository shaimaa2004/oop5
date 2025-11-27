using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop5
{
    internal class PushNotifactionSevic : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"push sent to {recipient} to {message}");
        }
    }
}
