using BookManagerApp.Model;
using BookManagerApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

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
    [ObservableProperty]
    public partial Shop? SelectedShop { get; set; }
    [ObservableProperty]
    public partial decimal TotalInventoryValue { get; set; }
    partial async void OnSelectedShopChanged(Shop? value)
    {
        if (!_isLoadingShop)
            await LoadInventoryAsync(value);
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

}

public class InventoryDisplay
{
    public int ShopId { get; set; }

    public string Isbn { get; set; } = null!;
    public string Title { get; set; } = null!;

    public int Balance { get; set; }


    public decimal InventoryValue { get; set; }

}