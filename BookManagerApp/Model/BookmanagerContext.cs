using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BookManagerApp.Model;

public partial class BookManagerContext : DbContext
{
    public BookManagerContext()
    {
    }

    public BookManagerContext(DbContextOptions<BookManagerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<BookDetail> BookDetails { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<InventoryBalance> InventoryBalances { get; set; }

    public virtual DbSet<InventoryDisplay> InventoryDisplays { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    public virtual DbSet<Shop> Shops { get; set; }

    public virtual DbSet<TitlesByAuthor> TitlesByAuthors { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

        var config = new ConfigurationBuilder().AddUserSecrets<BookManagerContext>().Build();

        var connectionString = new SqlConnectionStringBuilder()
        {
            DataSource = config["Server"],
            InitialCatalog = config["Database"],
            IntegratedSecurity = true,
            TrustServerCertificate = true
        }.ToString();

        optionsBuilder.UseSqlServer(connectionString);

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>(entity =>
        {
            entity.ToTable("Author");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Isbn);

            entity.ToTable(tb => tb.HasTrigger("trg_CheckUniqueISBN"));

            entity.Property(e => e.Isbn)
                .HasMaxLength(17)
                .HasColumnName("ISBN");
            entity.Property(e => e.GenreId).HasColumnName("GenreID");
            entity.Property(e => e.Language).HasMaxLength(30);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PublisherId).HasColumnName("PublisherID");
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Title).HasMaxLength(100);

            entity.HasOne(d => d.Genre).WithMany(p => p.Books)
                .HasForeignKey(d => d.GenreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Books_Genre");

            entity.HasOne(d => d.Publisher).WithMany(p => p.Books)
                .HasForeignKey(d => d.PublisherId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Books_Publisher");

            entity.HasMany(d => d.Authors).WithMany(p => p.Isbns)
                .UsingEntity<Dictionary<string, object>>(
                    "BooksAuthor",
                    r => r.HasOne<Author>().WithMany()
                        .HasForeignKey("AuthorId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BooksAuthor_Author"),
                    l => l.HasOne<Book>().WithMany()
                        .HasForeignKey("Isbn")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_BooksAuthor_Books"),
                    j =>
                    {
                        j.HasKey("Isbn", "AuthorId");
                        j.ToTable("BooksAuthor");
                        j.IndexerProperty<string>("Isbn")
                            .HasMaxLength(17)
                            .HasColumnName("ISBN");
                        j.IndexerProperty<int>("AuthorId").HasColumnName("AuthorID");
                    });
        });

        modelBuilder.Entity<BookDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("BookDetails");

            entity.Property(e => e.Author).HasMaxLength(4000);
            entity.Property(e => e.Genre).HasMaxLength(50);
            entity.Property(e => e.Isbn)
                .HasMaxLength(17)
                .HasColumnName("ISBN");
            entity.Property(e => e.Language).HasMaxLength(30);
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Publisher).HasMaxLength(50);
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("Genre");

            entity.HasIndex(e => e.GenreName, "IX_GenreName").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.GenreName).HasMaxLength(50);
        });

        modelBuilder.Entity<InventoryBalance>(entity =>
        {
            entity.HasKey(e => new { e.ShopId, e.Isbn });

            entity.ToTable("InventoryBalance");

            entity.Property(e => e.ShopId).HasColumnName("ShopID");
            entity.Property(e => e.Isbn)
                .HasMaxLength(17)
                .HasColumnName("ISBN");

            entity.HasOne(d => d.IsbnNavigation).WithMany(p => p.InventoryBalances)
                .HasForeignKey(d => d.Isbn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryBalance_Books");

            entity.HasOne(d => d.Shop).WithMany(p => p.InventoryBalances)
                .HasForeignKey(d => d.ShopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_InventoryBalance_ShopID");
        });

        modelBuilder.Entity<InventoryDisplay>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("InventoryDisplay");

            entity.Property(e => e.InventoryValue)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Inventory Value");
            entity.Property(e => e.Isbn)
                .HasMaxLength(17)
                .HasColumnName("ISBN");
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.ToTable("Publisher");

            entity.HasIndex(e => e.PublisherName, "IX_PublisherName").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.PublisherName).HasMaxLength(50);
        });

        modelBuilder.Entity<Shop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_ShopID");

            entity.ToTable("Shop");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.ShopName).HasMaxLength(50);
            entity.Property(e => e.Street).HasMaxLength(50);
        });

        modelBuilder.Entity<TitlesByAuthor>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("TitlesByAuthor");

            entity.Property(e => e.Genre).HasMaxLength(50);
            entity.Property(e => e.Isbn)
                .HasMaxLength(17)
                .HasColumnName("ISBN");
            entity.Property(e => e.Name).HasMaxLength(101);
            entity.Property(e => e.Title).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
