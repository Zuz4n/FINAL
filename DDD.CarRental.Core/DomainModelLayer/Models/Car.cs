using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;


namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public enum CarStatus
    {
        Free = 0,
        Busy = 1
    }

    public class Car : Entity, IAggregateRoot
    {
        public string RegistrationNumber { get; protected set; }
        public Position Position { get; protected set; }
        public Distance CurrentDistance { get; protected set; }
        public Distance TotalDistance { get; protected set; }
        public Money PricePerMin { get; protected set; }
        public CarStatus Status { get; protected set; }
        public double AverageRating { get; protected set; }

        private List<Review> _reviews;
        public IEnumerable<Review> Reviews => _reviews.AsReadOnly();


        protected Car() { }

        public Car(long carId, string registrationNumber, Position position, Money pricePerMin)
            : base(carId)
        {
            if (string.IsNullOrWhiteSpace(registrationNumber))
                throw new ArgumentNullException("Registration number is empty.");
            if (pricePerMin < Money.Zero)
                throw new ArgumentException("Price per minute is less than zero.");
            this.RegistrationNumber = registrationNumber;
            this.Position = position ?? throw new ArgumentNullException(nameof(position));
            this.PricePerMin = pricePerMin ?? throw new ArgumentNullException(nameof(pricePerMin));
            this.CurrentDistance = Distance.Zero;
            this.TotalDistance = Distance.Zero;
            this.Status = CarStatus.Free;
            this.AverageRating = 0;
            this._reviews = new List<Review>();
        }

        public void UpdatePosition(Position newPosition)
        {
            this.Position = newPosition ?? throw new ArgumentNullException(nameof(newPosition));
        }

        public void MarkAsRented()
        {
            if (Status != CarStatus.Free)
                throw new InvalidOperationException($"Car '{RegistrationNumber}' is not available.");

            Status = CarStatus.Busy;
            CurrentDistance = Distance.Zero;
        }

        public void MarkAsAvailable()
        {
            if (Status != CarStatus.Busy)
                throw new InvalidOperationException($"Car '{RegistrationNumber}' is not busy.");

            Status = CarStatus.Free;
        }
        public void AddReview(long reviewId, string title, string text, int rating, DateTime created, ReviewAuthor author)
        {
            Review review = new Review(reviewId, title, text, rating, created, author);
            _reviews.Add(review);
            CalculateAverageRating();
        }

        private void CalculateAverageRating()
        {
            double sum = 0;
            foreach (Review review in _reviews)
            {
                sum += review.Rating;
            }
            AverageRating = sum / _reviews.Count;
        }
    }
}
