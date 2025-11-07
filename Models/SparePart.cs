using System;
using System.Collections.Generic;

namespace AvaloniaDataBaseFirstComputerSystem.Models;

public partial class SparePart
{
    public string Id { get; set; } = null!;

    public string Name { get; set; } = null!;

    public double Price { get; set; }

    public string Functions { get; set; } = null!;
}
