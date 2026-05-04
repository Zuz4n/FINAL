using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.InfrastructureLayer
{
    public class NotificationService : INotificationService
    {
        public void Send(string recipient, string subject, string body)
        {
            Console.WriteLine($"[NOTIFICATION] To: {recipient}, Subject: {subject}, Body: {body}");
        }
    }
}
