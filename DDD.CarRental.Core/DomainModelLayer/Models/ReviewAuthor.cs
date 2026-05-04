using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DDD.SharedKernel.DomainModelLayer.Implementations;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class ReviewAuthor: ValueObject
    {
        public long DriverId { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        protected ReviewAuthor() { }

        public ReviewAuthor(long driverId, string firstName, string lastName)
        {
            DriverId = driverId;
            FirstName = firstName;
            LastName = lastName;
        }
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return DriverId;
        }
    }
}
