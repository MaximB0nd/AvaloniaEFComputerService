using System;
using System.Collections.Generic;

namespace AvaloniaDataBaseFirstComputerSystem;

public partial class FaultType
{
    public string Id { get; set; } = null!;

    public string ModelId { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Symptoms { get; set; } = null!;

    public string RepairMethods { get; set; } = null!;

    public virtual RepairModel Model { get; set; } = null!;
}
