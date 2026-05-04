using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Distance : ValueObject
    {
        public double Value { get; private set; }
        public string Unit { get; private set; }

        public static Distance Zero => new Distance(0, "km");

        protected Distance() { }

        public Distance(double value, string unit)
        {
            if (value < 0) throw new ArgumentException("Distance cannot be negative.");
            if (unit != "km" && unit != "miles") throw new ArgumentException("Wrong unit.");
            Value = value;
            Unit = unit;
        }
        //dodawanie odległości
        public Distance Add(Distance other)
        {
            Distance converted = other.ConvertTo(Unit);
            return new Distance(Value + converted.Value, Unit);
        }

        //odejmowanie odległości
        public Distance Subtract(Distance other)
        {
            Distance converted = other.ConvertTo(Unit);
            if (Value - converted.Value < 0) throw new ArgumentException("Distance cannot be negative.");
            return new Distance(Value - converted.Value, Unit);
        }
        //porównywanie, czy dystans jest większy od dystansu
        public bool GreaterThan(Distance other)
        {
            Distance converted = other.ConvertTo(Unit);
            return Value > converted.Value;
        }
        //porównywanie czy dystans jest mniejszt od dystansu
        public bool LessThan(Distance other)
        {
            Distance converted = other.ConvertTo(Unit);
            return Value < converted.Value;
        }
        //zamiana jednostek 
        public Distance ConvertTo(string unit)
        {
            if (Unit == unit) return new Distance(Value, Unit);
            if (Unit == "km" && unit == "miles") return new Distance(Value * 0.621371, "miles");
            if (Unit == "miles" && unit == "km") return new Distance(Value / 0.621371, "km");
            throw new ArgumentException("Cannot convert distance.");
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
            yield return Unit;
        }
    }

}
