using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Grocery.App.Views;

namespace Grocery.App.ViewModels
{
    public class ProductViewModel : BaseViewModel
    {
        private readonly IProductService _productService;

        public ObservableCollection<Product> Products { get; set; }
        public ICommand AddNewProductCommand { get; }

        public ProductViewModel(IProductService productService)
        {
            _productService = productService;
            Products = new ObservableCollection<Product>(_productService.GetAll());
            
            MessagingCenter.Subscribe<NewProductViewModel, Product>(this, "ProductAdded", (sender, newProduct) =>
            {
                Products.Add(newProduct); // Voegt direct toe aan de ObservableCollection
            });

            AddNewProductCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync(nameof(NewProductView));
            });
        }
    }
}