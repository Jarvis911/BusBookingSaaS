using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusBooking.Domain.Entities
{
    public enum PaymentStatus { Pending, Success, Failed, Refunded }


    public class Payment : BaseEntity
    {
        public Guid TicketId { get; set; }
        public Ticket? Ticket { get; set; }


        public string Provider { get; set; } = null!; // "MoMo"
        public string? ExternalTransactionId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public string? PayloadJson { get; set; }
    }
}
