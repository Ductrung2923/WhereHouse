using System;
using System.Collections.Generic;

namespace project_V3.Models;

public partial class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    public int WarehouseZoneId { get; set; }

    public int Quantity { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual WarehouseZone WarehouseZone { get; set; } = null!;
}
