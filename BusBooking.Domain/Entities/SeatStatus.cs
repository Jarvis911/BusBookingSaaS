using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public enum SeatState { Available, Reserved, Booked }


    // Represents the seat status for a specific Trip
    public class SeatStatus : BaseEntity
    {
        public Guid TripId { get; set; }
        public Trip? Trip { get; set; }
        public string SeatNumber { get; set; } = null!;
        public SeatState State { get; set; } = SeatState.Available;
        public Guid? TicketId { get; set; } // reference when booked
    }
}
