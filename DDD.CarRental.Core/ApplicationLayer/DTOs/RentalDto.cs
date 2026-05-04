using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.ApplicationLayer.DTOs
{
    public class RentalDto
    {
        public long RentalId { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public int TimeInMinutes { get; set; }
        public decimal TotalAmount { get; set; }
        public long DriverId { get; set; }
        public string DriverName { get; set; } //polaczone imie i nazwisko kierowcy 
        public long CarId { get; set; }
        public int FreeMinutesGranted { get; set; }
        public string RegistrationNumber { get; set; }
    }
}
