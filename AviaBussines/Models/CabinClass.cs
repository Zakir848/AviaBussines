using System;
using System.Collections.Generic;

namespace AviaBussines.Models;

public partial class CabinClass
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AirplaneCabineClass> AirplaneCabineClasses { get; set; } = new List<AirplaneCabineClass>();

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
