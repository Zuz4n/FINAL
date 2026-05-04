using DDD.CarRental.Core.DomainModelLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace DDD.CarRental.Core.InfrastructureLayer.EF.EntityConfigurations
{
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> driverConfiguration)
        {
            // ustawianie klucza głównego
            driverConfiguration.HasKey(d => d.Id);
            // klucz tabeli nie będzie generowany przez EF
            driverConfiguration.Property(d => d.Id).ValueGeneratedNever();
            // wykluczenie DomainsEvents z modelu relacyjnego - nie ma potrzeby zapisywania w bazie zdarzeń domenowych
            driverConfiguration.Ignore(d => d.DomainEvents);
            // nr prawa jazdy ma być unikalny
            driverConfiguration.HasIndex(d => d.LicenceNumber).IsUnique();

            driverConfiguration.Property(d => d.Status).HasConversion<int>();
            driverConfiguration.Property(d => d.IsVIP).IsRequired();
            driverConfiguration.Property(d => d.FreeMinutesBalance).IsRequired();
        }
    }

    
}
