using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public enum UserRole { SuperAdmin, CompanyAdmin, Staff, Customer }


    public class User : BaseEntity
    {
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? FullName { get; set; }
        public string? Phone { get; set; }
        public UserRole Role { get; set; }
    }
}
