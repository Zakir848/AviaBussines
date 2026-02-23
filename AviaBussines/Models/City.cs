using System;
using System.Collections.Generic;

namespace AviaBussines.Models;

public partial class City
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Country { get; set; } = null!;

    public string AirportCode { get; set; } = null!;

    public virtual ICollection<Schedule> ScheduleFromCities { get; set; } = new List<Schedule>();

    public virtual ICollection<Schedule> ScheduleToCities { get; set; } = new List<Schedule>();
}
