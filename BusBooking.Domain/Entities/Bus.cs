using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public enum BusType { Sleeper, Seater, Limousine }

    public class Bus : BaseEntity
    {
        public string Name { get; set; } = null!;
        public BusType Type { get; set; }
        public string? PlateNumber { get; set; }
        public int SeatCount { get; set; }
        // SeatLayout stored as JSON string to describe rows/cols/positions
        public string? SeatLayoutJson { get; set; }
    }
}
