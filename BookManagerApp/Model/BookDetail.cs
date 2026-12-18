namespace BookManagerApp.Model;

public partial class BookDetail
{
    public string Isbn { get; set; } = null!;
    public string? Authors { get; set; }

    public int? PublicationYear { get; set; }
    public string? Language { get; set; }

    public string Publisher { get; set; } = null!;
    public string? Genre { get; set; }


    public decimal SalePrice { get; set; }

    public decimal PurchasePrice { get; set; }
}
