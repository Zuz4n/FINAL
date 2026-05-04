using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Interfaces
{
    public interface IAddReviewService
    {
        void AddReview(long reviewId, string title, string text, int rating, DateTime created, Car car, Driver driver);
    }
}
