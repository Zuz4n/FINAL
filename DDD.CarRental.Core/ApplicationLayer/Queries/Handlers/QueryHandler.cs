using Dapper;
using DDD.CarRental.Core.ApplicationLayer.DTOs;
using DDD.CarRental.Core.ApplicationLayer.Mappers;
using DDD.CarRental.Core.DomainModelLayer.Models;
using DDD.CarRental.Core.InfrastructureLayer.EF;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DDD.CarRental.Core.ApplicationLayer.Queries.Handlers
{
    public class QueryHandler
    {
        private CarRentalDbContext _dbContext;
        private Mapper _mapper;

        public QueryHandler(CarRentalDbContext context, Mapper mapper)
        {
            _dbContext = context;
            _mapper = mapper;
        }

        public List<CarDto> Execute(GetAllCarsQuery query)
        {
            var cars = _dbContext.Cars.AsNoTracking().ToList();
            return cars.Select(c => _mapper.Map(c)).ToList();
        }

        public CarDto Execute(GetCarQuery query)
        {
            Car car = _dbContext.Cars
                .AsNoTracking()
                .Where(c => c.Id == query.CarId)
                .FirstOrDefault();

            if (car == null)
                throw new Exception($"Could not find car '{query.CarId}'");

            return _mapper.Map(car);
        }

        public List<DriverDto> Execute(GetAllDriversQuery query)
        {
            var drivers = _dbContext.Drivers
                .AsNoTracking()
                .ToList();

            return drivers.Select(d => _mapper.Map(d)).ToList();
        }

        public DriverDto Execute(GetDriverQuery query)
        {
            Driver driver = _dbContext.Drivers
                .AsNoTracking()
                .Where(d => d.Id == query.DriverId)
                .FirstOrDefault();

            if (driver == null)
                throw new Exception($"Could not find driver '{query.DriverId}'");

            return _mapper.Map(driver);
        }

        public List<RentalDto> Execute(GetAllRentalsQuery query)
        {
            string sql =
                $@"SELECT 
                    r.Id                                            AS {nameof(RentalDto.RentalId)},
                    r.StartedAt,
                    r.FinishedAt,
                    r.TotalAmount_Amount                            AS {nameof(RentalDto.TotalAmount)},
                    r.Driver_DriverId                               AS {nameof(RentalDto.DriverId)},
                    r.Driver_FirstName || ' ' || r.Driver_LastName  AS {nameof(RentalDto.DriverName)},
                    r.Car_CarId                                     AS {nameof(RentalDto.CarId)},
                    r.Car_RegistrationNumber                        AS {nameof(RentalDto.RegistrationNumber)},
                    r.FreeMinutesGranted
                FROM Rentals r";

            var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                var rentalViews = connection.Query<RentalDto>(sql).ToList();
                foreach (var r in rentalViews)
                {
                    if (r.FinishedAt.HasValue)
                    {
                        r.TimeInMinutes = (int)(r.FinishedAt.Value - r.StartedAt).TotalMinutes;
                    }
                }

                return rentalViews;
            }
        }

        public RentalDto Execute(GetRentalQuery query)
        {
            string sql =
                $@"SELECT 
                    r.Id AS {nameof(RentalDto.RentalId)},
                    r.StartedAt,
                    r.FinishedAt,
                    r.TotalAmount_Amount                            AS {nameof(RentalDto.TotalAmount)},
                    r.Driver_DriverId                               AS {nameof(RentalDto.DriverId)},
                    r.Driver_FirstName || ' ' || r.Driver_LastName  AS {nameof(RentalDto.DriverName)},
                    r.Car_CarId                                     AS {nameof(RentalDto.CarId)},
                    r.Car_RegistrationNumber                        AS {nameof(RentalDto.RegistrationNumber)},
                    r.FreeMinutesGranted
                FROM Rentals r WHERE r.Id = @rentalId";

            var connectionString = _dbContext.Database.GetDbConnection().ConnectionString;

            using (SqliteConnection connection = new SqliteConnection(connectionString))
            {
                var rentalDto = connection.QueryFirstOrDefault<RentalDto>(sql, new { rentalId = query.RentalId });

                if (rentalDto == null)
                    throw new Exception($"Could not find rental '{query.RentalId}'");

                if (rentalDto.FinishedAt.HasValue)
                {
                    rentalDto.TimeInMinutes = (int)(rentalDto.FinishedAt.Value - rentalDto.StartedAt).TotalMinutes;
                }

                return rentalDto;
            }

        }
        public CarDetailDto Execute(GetCarWithReviewsQuery query)
        {
            Car car = _dbContext.Cars
                .AsNoTracking()
                .Include(c => c.Reviews)
                .Where(c => c.Id == query.CarId)
                .FirstOrDefault();

            if (car == null)
                throw new Exception($"Could not find car '{query.CarId}'");

            return _mapper.MapDetail(car);
        }
    }
}
