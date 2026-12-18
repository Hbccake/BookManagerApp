using System;
using System.Collections.Generic;

namespace BookManagerApp.Model;

public partial class Shop
{
    public int Id { get; set; }

    public string ShopName { get; set; } = null!;

    public string? Street { get; set; }

    public string? City { get; set; }

    public virtual ICollection<InventoryBalance> InventoryBalances { get; set; } = new List<InventoryBalance>();
}
