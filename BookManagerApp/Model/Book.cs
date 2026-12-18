using System;
using System.Collections.Generic;

namespace BookManagerApp.Model;

public partial class Book
{
    public string Isbn { get; set; } = null!;

    public string Title { get; set; } = null!;

    public int? PublicationYear { get; set; }

    public int GenreId { get; set; }

    public string? Language { get; set; }

    public int PublisherId { get; set; }

    public decimal Price { get; set; }

    public decimal PurchasePrice { get; set; }

    public virtual Genre Genre { get; set; } = null!;

    public virtual ICollection<InventoryBalance> InventoryBalances { get; set; } = new List<InventoryBalance>();

    public virtual Publisher Publisher { get; set; } = null!;

    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();
}
