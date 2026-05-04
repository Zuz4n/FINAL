using DDD.CarRental.Core.ApplicationLayer.DTOs;
using DDD.CarRental.Core.DomainModelLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace DDD.CarRental.Core.ApplicationLayer.Mappers
{
    public class Mapper
    {
        public CarDto Map(Car car)
        {
            return new CarDto()
            {
                CarId = car.Id,
                RegistrationNumber = car.RegistrationNumber,
                PricePerMin = car.PricePerMin.Amount,
                XPosition = car.Position.XPosition,
                YPosition = car.Position.YPosition,
                CurrentDistance = car.CurrentDistance.Value,
                TotalDistance = car.TotalDistance.Value,
                Status = (DTOs.CarStatus)car.Status,
            };
        }

        public DriverDto Map(Driver d)
        {
            return new DriverDto()
            {
                DriverId = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                LicenceNumber = d.LicenceNumber,
                IsVIP = d.IsVIP,
                Status = (DTOs.DriverStatusDto)d.Status,
                FreeMinutesBalance = d.FreeMinutesBalance
            };
        }

        public RentalDto Map(Rental r)
        {
            return new RentalDto()
            {
                RentalId = r.Id,
                StartedAt = r.StartedAt,
                FinishedAt = r.FinishedAt,
                TotalAmount = r.TotalAmount.Amount,
                DriverId = r.Driver.DriverId,
                DriverName = $"{r.Driver.FirstName} {r.Driver.LastName}",
                RegistrationNumber = r.Car.RegistrationNumber,
                CarId = r.Car.CarId,
                FreeMinutesGranted = r.FreeMinutesGranted
            };
        }
        public CarDetailDto MapDetail(Car car)
        {
            return new CarDetailDto()
            {
                CarId = car.Id,
                RegistrationNumber = car.RegistrationNumber,
                PricePerMin = car.PricePerMin.Amount,
                AverageRating = car.AverageRating,
                Status = (DTOs.CarStatus)car.Status,
                Reviews = car.Reviews.Select(r => Map(r)).ToList(),
            };
        }

        public ReviewDto Map(Review r)
        {
            return new ReviewDto()
            {
                Id = r.Id,
                Title = r.Title,
                Text = r.Text,
                Rating = r.Rating,
                CreatedAt = r.CreatedAt,
                DriverId = r.Author.DriverId,
                DriverName = $"{r.Author.FirstName} {r.Author.LastName}",
            };
        }

    }
}
