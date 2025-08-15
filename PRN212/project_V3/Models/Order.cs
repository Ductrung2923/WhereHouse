using System;
using System.Collections.Generic;

namespace project_V3.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int PartnerId { get; set; }

    public int? ZoneId { get; set; }

    public int? ProductId { get; set; }

    public string OrderType { get; set; } = null!;

    public string OrderStatus { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Partner Partner { get; set; } = null!;

    public virtual Product? Product { get; set; }

    public virtual WarehouseZone? Zone { get; set; }
}
