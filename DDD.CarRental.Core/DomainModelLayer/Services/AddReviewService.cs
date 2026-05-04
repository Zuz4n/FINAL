using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Services
{
    public class AddReviewService : IAddReviewService
    {
        public void AddReview(long reviewId, string title, string text, int rating, DateTime created, Car car, Driver driver)
        {
            // reguła domenowa po stronie Driver: zablokowany kierowca nie może dodawać opinii
            if (driver.Status == DriverStatus.Blocked)
                throw new InvalidOperationException("Blocked driver cannot add reviews.");
            // snapshot autora — opinia nie zależy od późniejszych zmian w Driver
            var author = new ReviewAuthor(driver.Id, driver.FirstName, driver.LastName);
            // delegujemy do agregatu Car — Car sam zarządza opiniami i ratingiem
            car.AddReview(reviewId, title, text, rating, created, author);
        }
    }
}
