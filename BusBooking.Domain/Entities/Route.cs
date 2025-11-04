using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public class Route : BaseEntity
    {
        public string From { get; set; } = null!;
        public string To { get; set; } = null!;
        public double? DistanceKm { get; set; }
        public TimeSpan? Duration { get; set; }
    }
}
