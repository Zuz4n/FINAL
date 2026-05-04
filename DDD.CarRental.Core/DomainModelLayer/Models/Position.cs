using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Position : ValueObject
    {
        public double XPosition { get; private set; }
        public double YPosition { get; private set; }
        public string Unit { get; private set; } 

        protected Position() { }

        public Position(double xPosition, double yPosition, string unit = "km")
        {
            XPosition = xPosition;
            YPosition = yPosition;
            Unit = unit;
        }

        public Distance CalculateDistance(Position d) 
        {
            if (d == null) throw new ArgumentNullException("Position is null");

            var dx = XPosition - d.XPosition;
            var dy = YPosition - d.YPosition;
            var result = Math.Sqrt(dx * dx + dy * dy);

            return new Distance(result, Unit);
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return XPosition;
            yield return YPosition;
            yield return Unit;
        }
    }

}
