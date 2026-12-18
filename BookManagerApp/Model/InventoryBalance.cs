using System;
using System.Collections.Generic;

namespace BookManagerApp.Model;

public partial class InventoryBalance
{
    public int ShopId { get; set; }

    public string Isbn { get; set; } = null!;

    public int Balance { get; set; }

    public virtual Book IsbnNavigation { get; set; } = null!;

    public virtual Shop Shop { get; set; } = null!;
}
