using System;
using System.Collections.Generic;

namespace project_V3.Models;

public partial class Account
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    public bool IsPartner { get; set; }

    public bool IsCenter { get; set; }

    public int? PartnerId { get; set; }

    public virtual Partner? Partner { get; set; }

    public virtual ICollection<WarehouseZone> WarehouseZones { get; set; } = new List<WarehouseZone>();
}
