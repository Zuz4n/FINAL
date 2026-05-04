using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.ApplicationLayer.DTOs
{
    public class CarDetailDto
    {
        public long CarId { get; set; }
        public string RegistrationNumber { get; set; }
        public decimal PricePerMin { get; set; }
        public double AverageRating { get; set; }
        public CarStatus Status { get; set; }
        public List<ReviewDto> Reviews { get; set; }
    }
}
