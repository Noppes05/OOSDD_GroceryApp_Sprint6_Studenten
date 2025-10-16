using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Grocery.App.Views;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;

namespace Grocery.App.ViewModels
{
    public partial class NewProductViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly GlobalViewModel _global;

        [ObservableProperty] string name = "";
        [ObservableProperty] int stock = 0;
        [ObservableProperty] DateTime shelfLife = DateTime.Today;
        [ObservableProperty] decimal price = 0m;

        [ObservableProperty] string message = "";

        public NewProductViewModel(IProductService productService, GlobalViewModel global)
        {
            Title = "Nieuw product";
            _productService = productService;
            _global = global;
        }

        [RelayCommand]
        public async Task Save()
        {

            // Basic validatie
            if (string.IsNullOrWhiteSpace(Name))
            {
                Message = "Naam is verplicht";
                return;
            }
            if (Stock <= 0)
            {
                Message = "Voorraad mag niet negatief zijn";
                return;
            }
            if(ShelfLife < DateTime.Now)
            {
                Message = "Houdbaarheidsdatum moet in de toekomst liggen";
                return;
            }
            if (Price <= 0 || Price > 999.99m)
            {
                Message = "Prijs moet tussen 0 en 999.99 liggen";
                return;
            }

            var product = new Product(
                id: 0,
                name: Name.Trim(),
                stock: Stock,
                shelfLife: DateOnly.FromDateTime(ShelfLife),
                price: Price
            );

            product = _productService.Add(product);

            await Shell.Current.GoToAsync(nameof(ProductView));
        }

        [RelayCommand]
        public async Task Cancel()
        {
            await Shell.Current.GoToAsync(nameof(ProductView));
        }
    }
}