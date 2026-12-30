using System;
using System.Collections.Generic;

namespace BookManagerApp.Model;

public partial class InventoryDisplay
{
    public int? ShopId { get; set; }

    public string? Isbn { get; set; }

    public string? Title { get; set; }

    public int Balance { get; set; }

    public decimal? InventoryValue { get; set; }
}
