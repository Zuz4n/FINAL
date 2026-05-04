using DDD.CarRental.Core.DomainModelLayer.Events;
using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Text;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Rental : Entity, IAggregateRoot
    {
        public DateTime StartedAt { get; protected set; }
        public DateTime? FinishedAt { get; protected set; }
        public Money TotalAmount { get; protected set; }

        public int FreeMinutesGranted { get; protected set; }

        public Renter Driver { get; protected set; }
        public RentedCar Car { get; protected set; }

        private IFreeMinutesPolicy _policy;

        protected Rental() { }

        public Rental(long rentalId, RentedCar car, Renter driver, DateTime startedAt)
          : base(rentalId)
        {
            if (car == null) throw new ArgumentNullException("Car is null");
            if (driver == null) throw new ArgumentNullException("Driver is null");

            this.Car = car;
            this.Driver = driver;
            this.StartedAt = startedAt;
            this.TotalAmount = new Money(0);

            this.AddDomainEvent(new CarRentedDomainEvent(this));
        }

        public void RegisterPolicy(IFreeMinutesPolicy policy)
        {
            this._policy = policy ?? throw new ArgumentNullException("Empty free minutes policy");
        }

        public void End(DateTime finished)
        {
            if (this.FinishedAt.HasValue)
                throw new InvalidOperationException("Rental has already been finished.");

            if (finished < StartedAt)
                throw new ArgumentException("Exit date and time is earlier than enter date and time.");

            this.FinishedAt = finished;

            int totalMinutes = (int)(this.FinishedAt.Value - StartedAt).TotalMinutes;

            if (this._policy != null)
            {
                int policyLimit = this._policy.GetFreeMinutes();
                this.FreeMinutesGranted = Math.Min(totalMinutes, policyLimit);
            }
            else
            {
                this.FreeMinutesGranted = 0;
            }

            int payableMinutes = Math.Max(0, totalMinutes - FreeMinutesGranted);
            this.TotalAmount = this.Car.PricePerMin.MultiplyBy(payableMinutes);
            this.AddDomainEvent(new CarReturnedDomainEvent(this));
        }
    }

}
