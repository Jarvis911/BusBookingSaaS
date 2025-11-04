using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public class Company
    {
        public string Name { get; set; } = null!;
        public string? Slug { get; set; }
        public string? Subdomain { get; set; }
        public string? ContactInfo { get; set; }
        public string? SettingsJson { get; set; }
    }
}
