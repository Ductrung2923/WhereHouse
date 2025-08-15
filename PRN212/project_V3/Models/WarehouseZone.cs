using System;
using System.Collections.Generic;

namespace project_V3.Models;

public partial class WarehouseZone
{
    public int ZoneId { get; set; }

    public int WarehouseId { get; set; }

    public string ZoneName { get; set; } = null!;

    public int? KeeperId { get; set; }


    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual Account? Keeper { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual Warehouse Warehouse { get; set; } = null!;
}
