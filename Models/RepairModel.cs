using System;
using System.Collections.Generic;
using AvaloniaDataBaseFirstComputerSystem.Models;

namespace AvaloniaDataBaseFirstComputerSystem.Models;

public partial class RepairModel
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Type { get; set; } = null!;

    public string Producer { get; set; } = null!;

    public string Properties { get; set; } = null!;

    public string Features { get; set; } = null!;

    public DateTime DoDate { get; set; }

    public virtual ICollection<FaultType> FaultTypes { get; set; } = new List<FaultType>();
}
