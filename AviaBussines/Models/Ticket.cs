using System;
using System.Collections.Generic;
using System.Text;

namespace AviaBussines.Models
{
    public partial class Ticket
    {
        public int Id { get; set; }

        public string PassengerName { get; set; }

        public string? SeatNumber { get; set; }

        public int ScheduleId { get; set; }

        public decimal? Price { get; set; }

        public virtual Schedule? Schedule { get; set; }
    }
}
