using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace BookManagerApp.ViewModel;

public partial class InventoryViewModel : ViewModelBase
{

    public InventoryViewModel(IDialogService dialogService) : base(dialogService)
    {
    }

    private bool _isLoadingShop;
    [ObservableProperty]

    public partial ObservableCollection<Shop> Shops { get; set; } = [];
    public ObservableCollection<Book> Books { get; } = new ObservableCollection<Book>();

    public ObservableCollection<InventoryDisplay> Inventories { get; } = new ObservableCollection<InventoryDisplay>();
    public ObservableCollection<Shop> DestinationShops { get; } = [];
    [ObservableProperty]
    private Shop? _destinationShop;
    [ObservableProperty]
    private InventoryDisplay? _selectedBook;
    [ObservableProperty]
    private int _quantity = 1;
    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    public partial Shop? SelectedShop { get; set; }
    [ObservableProperty]
    public partial decimal TotalInventoryValue { get; set; }

    partial async void OnSelectedShopChanged(Shop? value)
    {
        if (!_isLoadingShop)
            await LoadInventoryAsync(value);
        DestinationShops.Clear();
        if (value == null) return;

        foreach (var shop in Shops.Where(s => s.Id != value.Id))
        {
            DestinationShops.Add(shop);
        }

        if (DestinationShop?.Id == value.Id)
        {
            DestinationShop = null;
        }

    }


    protected override async Task LoadDataAsync()
    {
        using var db = new BookmanagerContext();
        var shops = await db.Shops
             .AsNoTracking()

             .ToListAsync();
        var selectedShopId = SelectedShop?.Id;
        _isLoadingShop = true;

        try
        {
            Shops = new ObservableCollection<Shop>(shops);
            if (selectedShopId is not null)
                SelectedShop = Shops.FirstOrDefault(shop => shop.Id == selectedShopId);
        }
        finally
        {
            _isLoadingShop = false;
        }
        if (SelectedShop is not null)
            await LoadInventoryAsync(SelectedShop);

    }

    private async Task LoadInventoryAsync(Shop? selectedShop)
    {
        if (selectedShop is null)
        {
            Inventories.Clear();
            TotalInventoryValue = 0;
            return;
        }
        using var db = new BookmanagerContext();
        try
        {

            var inventory = await db.InventoryBalances
                .AsNoTracking()
                .Where(ib => ib.ShopId == selectedShop.Id)
                .OrderByDescending(ib => ib.Balance)
                .Select(ib => new InventoryDisplay
                {
                    ShopId = ib.ShopId,
                    Isbn = ib.Isbn,
                    Title = ib.IsbnNavigation.Title,
                    Balance = ib.Balance,
                    InventoryValue = ib.Balance * ib.IsbnNavigation.PurchasePrice,

                })
                .ToListAsync();

            if (SelectedShop.Id != selectedShop.Id) return;

            Inventories.Clear();
            foreach (var item in inventory)

                Inventories.Add(item);


            TotalInventoryValue = inventory.Sum(item => item.InventoryValue);
        }
        catch (Exception e)
        {
            MessageBox.Show($"Could not load from database: {e.Message}");
        }
    }

    [RelayCommand]
    private async Task MoveBookAsync()
    {
        if (SelectedShop is null || DestinationShop is null || SelectedBook is null)
        {
            StatusMessage = "Select a source shop, destination shop, and book.";
            return;
        }

        if (SelectedShop.Id == DestinationShop.Id)
        {
            StatusMessage = "Choose two different shops.";
            return;
        }

        if (Quantity <= 0)
        {
            StatusMessage = "Quantity must be greater than zero.";
            return;
        }

        using var db = new BookmanagerContext();

        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync();

            var sourceBalance = await db.InventoryBalances.SingleOrDefaultAsync(balance =>
                balance.ShopId == SelectedShop.Id &&
                balance.Isbn == SelectedBook.Isbn);

            if (sourceBalance is null || sourceBalance.Balance < Quantity)
            {
                StatusMessage = "The source shop does not have enough copies.";
                return;
            }

            var destinationBalance = await db.InventoryBalances.SingleOrDefaultAsync(balance =>
                balance.ShopId == DestinationShop.Id &&
                balance.Isbn == SelectedBook.Isbn);

            sourceBalance.Balance -= Quantity;

            if (destinationBalance is null)
            {
                db.InventoryBalances.Add(new InventoryBalance
                {
                    ShopId = DestinationShop.Id,
                    Isbn = SelectedBook.Isbn,
                    Balance = Quantity
                });
            }
            else
            {
                destinationBalance.Balance += Quantity;
            }

            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            StatusMessage = "Transfer successful!";
            await LoadInventoryAsync(SelectedShop);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Transfer failed: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task RemoveFromInventoryAsync()
    {
        if (SelectedShop is null || SelectedBook is null)
        {
            StatusMessage = "Select a shop and book to remove.";
            return;
        }

        if (Quantity <= 0)
        {
            StatusMessage = "Quantity must be greater than zero.";
            return;
        }

        using var db = new BookmanagerContext();
        try
        {
            var balance = await db.InventoryBalances.SingleOrDefaultAsync(book =>
                    book.ShopId == SelectedShop.Id &&
                    book.Isbn == SelectedBook.Isbn);
            if (balance is null || balance.Balance <= 0)
            {
                StatusMessage = "This book is not in the selected shops inventory";
                return;
            }

            var quantityToRemove = Quantity;
            if (Quantity > balance.Balance)
            {
                var result = MessageBox.Show($"Only {balance.Balance} copies are available, remove all available copies?", "Insufficient Inventory", MessageBoxButton.YesNo);

                if (result != MessageBoxResult.Yes) return;
                quantityToRemove = balance.Balance;
            }
            balance.Balance -= quantityToRemove;

            if (balance.Balance == 0)
                db.InventoryBalances.Remove(balance);
            await db.SaveChangesAsync();
            StatusMessage = $"Removed: {quantityToRemove} copies of {SelectedBook.Title}.";
            await LoadInventoryAsync(SelectedShop);

        }
        catch (Exception e)
        {
            StatusMessage = $"Could not remove books: {e.Message}";
        }
    }
    [RelayCommand]
    private async Task AddToInventoryAsync(Shop shop)
    {
        if (SelectedShop is null || SelectedBook is null)
        {
            StatusMessage = "Select a shop and book to Add.";
            return;
        }
        if (Quantity <= 0)
        {
            StatusMessage = "Quantity must be greater than zero.";
            return;
        }
        using var db = new BookmanagerContext();

        try
        {
            var balance = await db.InventoryBalances.SingleOrDefaultAsync(book =>
                    book.ShopId == SelectedShop.Id &&
                    book.Isbn == SelectedBook.Isbn);
            if (balance is null)
            {
                db.InventoryBalances.Add(new InventoryBalance
                {
                    ShopId = SelectedShop.Id,
                    Isbn = SelectedBook.Isbn,
                    Balance = Quantity
                });
            }
            else
            {
                balance.Balance += Quantity;
            }


            await db.SaveChangesAsync();
            StatusMessage = $"Added: {Quantity} copies of {SelectedBook.Title}.";
            await LoadInventoryAsync(SelectedShop);

        }
        catch (Exception e)
        {
            StatusMessage = $"Could not add books: {e.Message}";
        }
    }

}

public class InventoryDisplay
{
    public int ShopId { get; set; }

    public string Isbn { get; set; } = null!;
    public string Title { get; set; } = null!;

    public int Balance { get; set; }


    public decimal InventoryValue { get; set; }

}