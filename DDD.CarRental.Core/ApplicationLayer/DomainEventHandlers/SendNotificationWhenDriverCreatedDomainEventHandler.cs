using DDD.CarRental.Core.DomainModelLayer.Events;
using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.SharedKernel.ApplicationLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.ApplicationLayer.DomainEventHandlers
{
    public class SendNotificationWhenDriverCreatedDomainEventHandler : IEventHandler<DriverCreatedDomainEvent>
    {
        private INotificationService _notificationService;

        public SendNotificationWhenDriverCreatedDomainEventHandler(INotificationService notificationService)
        {
            this._notificationService = notificationService;
        }

        public void Handle(DriverCreatedDomainEvent eventData)
        {
            string recipient = $"{eventData.FirstName} {eventData.LastName}";
            string subject = "Witamy w systemie CarRental!";
            string body = $"Kierowca {eventData.FirstName} {eventData.LastName} (prawo jazdy: {eventData.LicenceNumber}) został zarejestrowany.";

            this._notificationService.Send(recipient, subject, body);
        }
    }
}
