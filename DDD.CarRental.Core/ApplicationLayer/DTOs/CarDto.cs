using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.ApplicationLayer.DTOs
{
    public enum CarStatus
    {
        Free = 0,
        Busy = 1,
    }
    public class CarDto
    {
        public long CarId { get; set; }
        public string RegistrationNumber { get; set; }
        public decimal PricePerMin { get; set; }
        public double XPosition { get; set; }
        public double YPosition { get; set; }
        public double CurrentDistance { get; set; }
        public double TotalDistance { get; set; }
        public CarStatus Status { get; set; }
    }
}
