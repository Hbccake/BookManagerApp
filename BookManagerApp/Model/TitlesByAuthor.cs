namespace BookManagerApp.Model;

public partial class TitlesByAuthor
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Isbn { get; set; } = null!;
    public string? Title { get; set; }

    public string? Genre { get; set; }
}
