using System;
using System.Collections.Generic;

namespace AviaBussines.Models;

public partial class AirplaneCabineClass
{
    public int Id { get; set; }

    public int? AirplaneId { get; set; }

    public int? CabinClassId { get; set; }

    public int SeatCount { get; set; }

    public virtual Airplane? Airplane { get; set; }

    public virtual CabinClass? CabinClass { get; set; }
}
