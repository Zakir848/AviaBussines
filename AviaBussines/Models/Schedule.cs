using System;
using System.Collections.Generic;

namespace AviaBussines.Models;

public partial class Schedule
{
    public int Id { get; set; }

    public DateTime DepartureTime { get; set; }

    public DateTime ArrivalTime { get; set; }

    public int? AirplaneId { get; set; }

    public int? FromCityId { get; set; }

    public int? ToCityId { get; set; }

    public int CabinClassId { get; set; }

    public decimal BasePrice { get; set; }

    public virtual Airplane? Airplane { get; set; }

    public virtual CabinClass CabinClass { get; set; } = null!;

    public virtual City? FromCity { get; set; }

    public virtual City? ToCity { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
