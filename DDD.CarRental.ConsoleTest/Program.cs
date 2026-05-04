using DDD.CarRental.Core.ApplicationLayer.Commands.Handlers;
using DDD.CarRental.Core.ApplicationLayer.DomainEventHandlers;
using DDD.CarRental.Core.ApplicationLayer.Mappers;
using DDD.CarRental.Core.ApplicationLayer.Queries.Handlers;
using DDD.CarRental.Core.DomainModelLayer.Events;
using DDD.CarRental.Core.DomainModelLayer.Factories;
using DDD.CarRental.Core.DomainModelLayer.Interfaces;
using DDD.CarRental.Core.DomainModelLayer.Services;
using DDD.CarRental.Core.InfrastructureLayer;
using DDD.CarRental.Core.InfrastructureLayer.EF;
using DDD.SharedKernel.ApplicationLayer;
using DDD.SharedKernel.DomainModelLayer;
using DDD.SharedKernel.InfrastructureLayer.Implementations;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace DDD.CarRental.ConsoleTest
{
    class Program
    {
        static void Main(string[] args)
        {
            // create and configure DI container
            IServiceCollection serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            // create TestSuit & run scenario test
            var testSuit = new TestSuit(serviceCollection);
            testSuit.Run();
        }

        static private void ConfigureServices(IServiceCollection serviceCollection)
        {
            // intializing and registering EscapeRoomDbContext
            var context = TestUtils.InitializeCarRentalContext();
            serviceCollection.AddSingleton(context);

            // registering command and query handlers
            serviceCollection.AddSingleton<CommandHandler>();
            serviceCollection.AddSingleton<QueryHandler>();

            // registering event publisher and handlers
            serviceCollection.AddSingleton<IDomainEventPublisher, SimpleEventPublisher>();
            serviceCollection.AddSingleton<IEventHandler<CarRentedDomainEvent>, MarkCarAsRentedWhenCarRentedDomainEventHandler>();
            serviceCollection.AddSingleton<IEventHandler<CarReturnedDomainEvent>, MarkCarAsAvailableWhenCarReturnedDomainEventHandler>();
            serviceCollection.AddSingleton<IEventHandler<DriverCreatedDomainEvent>, SendNotificationWhenDriverCreatedDomainEventHandler>();

            // registering infrastructure services
            serviceCollection.AddSingleton<INotificationService, NotificationService>();

            // registering Unit of Work and repos
            serviceCollection.AddSingleton<ICarRentalUnitOfWork, CarRentalUnitOfWork>();
            serviceCollection.AddSingleton<IDriverRepository, DriverRepository>();
            serviceCollection.AddSingleton<ICarRepository, CarRepository>();
            serviceCollection.AddSingleton<IRentalRepository, RentalRepository>();

            // registering domain model services, factories
            serviceCollection.AddSingleton<FreeMinutesPolicyFactory>();
            serviceCollection.AddSingleton<RentalFactory>();
            serviceCollection.AddSingleton<IPositionService, PositionService>();
            serviceCollection.AddSingleton<IAddReviewService, AddReviewService>();
            serviceCollection.AddSingleton<Mapper>();
        }
    }

}