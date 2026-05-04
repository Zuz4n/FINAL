using DDD.CarRental.Core.DomainModelLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.InfrastructureLayer.EF.EntityConfigurations
{
    public class RentalConfiguration : IEntityTypeConfiguration<Rental>
    {
        public void Configure(EntityTypeBuilder<Rental> rentalConfiguration)
        {
            rentalConfiguration.HasKey(r => r.Id);
            rentalConfiguration.Property(r => r.Id).ValueGeneratedNever();
            // wykluczenie DomainEvents z modelu relacyjnego
            rentalConfiguration.Ignore(r => r.DomainEvents);

            rentalConfiguration.OwnsOne(r => r.TotalAmount, m =>
            {
                m.Property(x => x.Amount).HasColumnName("TotalAmount_Amount");
                m.Property(x => x.Currency).HasColumnName("TotalAmount_Currency");
            });

            // snapshot drivera
            //jak kierowca zmieni imie/nazwisko, czy bedzie mial nowe prawo jazdy to nie wplynie to na poprzednie wizyty
            rentalConfiguration.OwnsOne(r => r.Driver, db =>
            {
                db.Property(d => d.DriverId).HasColumnName("Driver_DriverId");
                db.Property(d => d.FirstName).HasColumnName("Driver_FirstName");
                db.Property(d => d.LastName).HasColumnName("Driver_LastName");
                db.Property(d => d.LicenceNumber).HasColumnName("Driver_LicenceNumber");
            });


            //snapshot auta
            //jak sie zmieni cena auta albo numer rejestracyjny to zostana te same dane dot. poprzednich przejazdow 
            rentalConfiguration.OwnsOne(r => r.Car, cb =>
            {
                cb.Property(c => c.CarId).HasColumnName("Car_CarId");
                cb.Property(c => c.RegistrationNumber).HasColumnName("Car_RegistrationNumber");

                // zagnieżdżony owned type Money wewnątrz VisitedRoom
                cb.OwnsOne(c => c.PricePerMin, pm =>
                {
                    pm.Property(m => m.Amount).HasColumnName("Car_PricePerMin_Amount");
                    pm.Property(m => m.Currency).HasColumnName("Car_PricePerMin_Currency");
                });
            });

        }
    }
}
