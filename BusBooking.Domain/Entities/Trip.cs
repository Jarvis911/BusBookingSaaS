using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public enum TripStatus { Scheduled, Cancelled, Completed }


    public class Trip : BaseEntity
    {
        public Guid RouteId { get; set; }
        public Route? Route { get; set; }


        public Guid BusId { get; set; }
        public Bus? Bus { get; set; }


        public DateTime DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public decimal Price { get; set; }
        public TripStatus Status { get; set; } = TripStatus.Scheduled;


        // optional: per-trip seat statuses stored separately
        public ICollection<SeatStatus>? SeatStatuses { get; set; }
    }
}
