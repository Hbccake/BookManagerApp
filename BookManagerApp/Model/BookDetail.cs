using System;
using System.Collections.Generic;

namespace BookManagerApp.Model;

public partial class BookDetail
{
    public string Isbn { get; set; } = null!;

    public string? Author { get; set; }

    public int? PublicationYear { get; set; }

    public string? Language { get; set; }

    public string Publisher { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public decimal PurchasePrice { get; set; }

    public decimal Price { get; set; }
}
