using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public enum BookingStatus { Pending, Confirmed, Cancelled, Refunded }


    public class Ticket : BaseEntity
    {
        public Guid TripId { get; set; }
        public Trip? Trip { get; set; }


        public string SeatNumber { get; set; } = null!;
        public Guid? CustomerId { get; set; }
        public Customer? Customer { get; set; }


        public BookingStatus Status { get; set; } = BookingStatus.Pending;
        public decimal Price { get; set; }
        public string? QrCodeToken { get; set; }
    }
}
