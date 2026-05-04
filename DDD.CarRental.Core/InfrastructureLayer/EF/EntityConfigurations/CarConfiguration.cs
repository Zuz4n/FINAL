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
    public class CarConfiguration : IEntityTypeConfiguration<Car>
    {
        public void Configure(EntityTypeBuilder<Car> carConfiguration)
        {
            // Ustawianie klucza głównego
            carConfiguration.HasKey(c => c.Id);
            // klucz tabeli nie będzie generowany przez EF
            carConfiguration.Property(c => c.Id).ValueGeneratedNever();
            // rejestracja ma być unikalna
            carConfiguration.HasIndex(c => c.RegistrationNumber).IsUnique();
            // Wykluczenie DomainEvents z modelu relacyjnego
            carConfiguration.Ignore(c => c.DomainEvents);

            carConfiguration.OwnsOne(c => c.Position, p =>
            {
                p.Property(x => x.XPosition).HasColumnName("XPosition");
                p.Property(x => x.YPosition).HasColumnName("YPosition");
            });

            carConfiguration.OwnsOne(c => c.CurrentDistance);
            carConfiguration.OwnsOne(c => c.TotalDistance);

            carConfiguration.OwnsOne(c => c.PricePerMin);

            carConfiguration.Property(c => c.Status)
                .HasConversion<int>();
          
            carConfiguration.OwnsMany(c => c.Reviews, r =>
            {
                r.HasKey(x => x.Id);
                r.Property(x => x.Id).ValueGeneratedNever();
                r.Ignore(x => x.DomainEvents);
                r.OwnsOne(x => x.Author);
                r.WithOwner().HasForeignKey("CarId");
                r.ToTable("Reviews");
            });

        }
    }
}
