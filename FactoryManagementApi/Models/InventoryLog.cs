using System;
using System.Collections.Generic;

namespace FactoryManagementApi.Models;

public partial class InventoryLog
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int OldStock { get; set; }

    public int NewStock { get; set; }

    public string Changer { get; set; } = null!;

    public DateTime Timestamp { get; set; }
}
