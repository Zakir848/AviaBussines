using System;
using System.Collections.Generic;

namespace AviaBussines.Models;

public partial class Airplane
{
    public int Id { get; set; }

    public string Vendor { get; set; } = null!;

    public string Model { get; set; } = null!;

    public int Capacity { get; set; }

    public int? CapitanPilotId { get; set; }

    public int? AssistantPilotId { get; set; }

    public virtual ICollection<AirplaneCabineClass> AirplaneCabineClasses { get; set; } = new List<AirplaneCabineClass>();

    public virtual PilotsInfo? AssistantPilot { get; set; }

    public virtual PilotsInfo? CapitanPilot { get; set; }

    public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
}
