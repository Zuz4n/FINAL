using DDD.CarRental.Core.ApplicationLayer.Commands;
using DDD.CarRental.Core.ApplicationLayer.Commands.Handlers;
using DDD.CarRental.Core.ApplicationLayer.Queries;
using DDD.CarRental.Core.ApplicationLayer.Queries.Handlers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.ComponentModel;

namespace DDD.CarRental.ConsoleTest
{
    public class TestSuit
    {
        private IServiceProvider _serviceProvide;

        private CommandHandler _commandHandler;
        private QueryHandler _queryHandler;

        public TestSuit(IServiceCollection serviceCollection)
        {
            _serviceProvide = serviceCollection.BuildServiceProvider();
           
            _commandHandler = _serviceProvide.GetRequiredService<CommandHandler>();
            _queryHandler = _serviceProvide.GetRequiredService<QueryHandler>();
        }

        public void Run()
        {
            long carId1 = 101;
            long carId2 = 102;
            long driverId1 = 201;
            long driverId2 = 202;
            long rentalId1 = 301;
            long rentalId2 = 302;
            long reviewId1 = 401;
            long reviewId2 = 402;

            // tworzymy samochody   
            _commandHandler.Execute(new CreateCarCommand()
            {
                CarId = carId1,
                RegistrationNumber = "KR11223",
                PricePerMin = 1.5m,
                XPosition = 52.22,
                YPosition = 21.01
            });
            _commandHandler.Execute(new CreateCarCommand()
            {
                CarId = carId2,
                RegistrationNumber = "RST11111",
                PricePerMin = 2.5m,
                XPosition = 67.67,
                YPosition = 10.10
            });

            // pobieramy info o samochodach 
            Console.WriteLine("Utworzono samochody:");


            var cars = _queryHandler.Execute(new GetAllCarsQuery());
            foreach (var car in cars)
            {
                Console.WriteLine($"Id: {car.CarId}, Rejestracja: {car.RegistrationNumber}, Cena: {car.PricePerMin}");
            }

            // tworzymy kierowców (VIP i Zwykły)
            _commandHandler.Execute(new CreateDriverCommand()
            {
                DriverId = driverId1,
                FirstName = "Tomasz",
                LastName = "Kowalski",
                LicenceNumber = "PRAWO-101",
                IsVIP = true
            });
            _commandHandler.Execute(new CreateDriverCommand()
            {
                DriverId = driverId2,
                FirstName = "Jan",
                LastName = "Opolski",
                LicenceNumber = "PRAWO-102",
                IsVIP = false
            });

            // pobieramy info o kierowcach
            Console.WriteLine("\nUtworzono kierowców:");


            var drivers = _queryHandler.Execute(new GetAllDriversQuery());
            foreach (var driver in drivers)
            {
                Console.WriteLine($"Id: {driver.DriverId}, Nazwa: {driver.FirstName} {driver.LastName}");
            }


            // tomasz kowalski wynajmuje samochod na 90 min, ale jest VIP więc powinien zaplacic za jedynie 30 minut, co daje sume do zaplaty 45 zl
           // jest zrobione jako Started zgodnie z poleceniem, a nie jak w escaperoom plannedduration
            Console.WriteLine("\n Kowalski (VIP) wynajmuje samochod na 90 minut...");
            _commandHandler.Execute(new RentCarCommand()
            {
                RentalId = rentalId1,
                CarId = carId1,
                DriverId = driverId1,
                StartedAt = new DateTime(2024, 1, 1, 12, 0, 0) 
            });

            _commandHandler.Execute(new ReturnCarCommand()
            {
                RentalId = rentalId1,
                FinishedAt = new DateTime(2024, 1, 1, 13, 30, 0) 
            });

            var finishedRental1 = _queryHandler.Execute(new GetRentalQuery() { RentalId = rentalId1 });
            Console.WriteLine($"[TOMASZ] Koszt: {finishedRental1.TotalAmount} PLN, Wykorzystano darmowych minut: {finishedRental1.FreeMinutesGranted}");

            //jan kowalski wynajmuje samochod na 60 minut, nie jest VIP - oczekwiana kwota do zaplaty = 150zl, wynajmuje drozsze auto 
            Console.WriteLine("\n[KOMENDA] Jan Opolski wynajmuje auto na 60 minut...");
            _commandHandler.Execute(new RentCarCommand()
            {
                RentalId = rentalId2,
                CarId = carId2,
                DriverId = driverId2,
                StartedAt = new DateTime(2024, 1, 1, 15, 0, 0) 
            });

            _commandHandler.Execute(new ReturnCarCommand()
            {
                RentalId = rentalId2,
                FinishedAt = new DateTime(2024, 1, 1, 16, 0, 0)
            });

            var finishedRental2 = _queryHandler.Execute(new GetRentalQuery() { RentalId = rentalId2 });
            Console.WriteLine($"[JAN] Koszt: {finishedRental2.TotalAmount} PLN, Wykorzystano darmowych minut: {finishedRental2.FreeMinutesGranted}");


            Console.WriteLine("\n Historia wynajmu w salonie: ");
            var wynajmy = _queryHandler.Execute(new GetAllRentalsQuery());
            foreach (var wynajem in wynajmy)
            {
                Console.WriteLine($"Id wynajmu: {wynajem.RentalId}, Id kierowcy: {wynajem.DriverId}, Auto: {wynajem.RegistrationNumber}, Rozpoczęcie: {wynajem.StartedAt}, Zakończenie: {wynajem.FinishedAt}, Do zapłaty: {wynajem.TotalAmount}");
            }

            _commandHandler.Execute(new AddReviewCommand()
            {
                ReviewId = reviewId1,
                CreatedAt = new DateTime(2024, 1, 2, 10, 0, 0),
                Title = "Swietne auto",
                Text = "Bardzo wygodny samochod, polecam",
                Rating = 5,
                DriverId = driverId1,
                CarId = carId1
            });

            _commandHandler.Execute(new AddReviewCommand()
            {
                ReviewId = reviewId2,
                CreatedAt = new DateTime(2024, 1, 2, 12, 0, 0),
                Title = "Przecietne",
                Text = "Nic specjalnego",
                Rating = 3,
                DriverId = driverId2,
                CarId = carId1
            });

            Console.WriteLine("\nOpinie o samochodzie KR11223:");
            var carDetail = _queryHandler.Execute(new GetCarWithReviewsQuery() { CarId = carId1 });
            Console.WriteLine($"Auto: {carDetail.RegistrationNumber}, Sredni rating: {carDetail.AverageRating}");
            foreach (var review in carDetail.Reviews)
            {
                Console.WriteLine($"  Id: {review.Id}, Autor: {review.DriverName}, Tytul: {review.Title}, Tresc: {review.Text}, Rating: {review.Rating}");
            }



            Console.ReadLine();
        }
    }
}

