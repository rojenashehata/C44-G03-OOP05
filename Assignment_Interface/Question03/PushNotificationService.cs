using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question03
{
    public class PushNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {


            if (!string.IsNullOrWhiteSpace(recipient))
            {

                Console.WriteLine($"{message}\n  Pushed Notification To {recipient}");
            }
            else
                Console.WriteLine("Invalid Recipient input");


        }
    }
}
