using CommunityToolkit.Mvvm.Input;
using Grocery.App.Views;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    public partial class ProductViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private readonly GlobalViewModel _global;
        public ObservableCollection<Product> Products { get; set; }

        public ProductViewModel(IProductService productService, GlobalViewModel global)
        {
            _productService = productService;
            _global = global;
            Products = [];
            foreach (Product p in _productService.GetAll()) Products.Add(p);
        }
        [RelayCommand]
        public async Task AddProduct()
        {
            if(_global.Client != null || _global.Client.Role == Role.Admin)
            {
                await Shell.Current.GoToAsync(nameof(NewProductView));
            }
            else
            {
                await Shell.Current.DisplayAlert("Toegang geweigerd", "Alleen admins mogen producten aanmaken.", "OK");
                return;
            }
            
        }
    }
}
