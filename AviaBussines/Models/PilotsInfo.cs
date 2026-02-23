using System;
using System.Collections.Generic;

namespace AviaBussines.Models;

public partial class PilotsInfo
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public int Age { get; set; }

    public decimal Salary { get; set; }

    public virtual ICollection<Airplane> AirplaneAssistantPilots { get; set; } = new List<Airplane>();

    public virtual ICollection<Airplane> AirplaneCapitanPilots { get; set; } = new List<Airplane>();
}
