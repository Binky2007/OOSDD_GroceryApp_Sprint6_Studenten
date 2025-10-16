using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;
using System;

namespace Grocery.App.ViewModels
{
    public partial class NewProductViewModel : ObservableObject
    {
        private readonly IProductRepository _productRepository;

        [ObservableProperty]
        private int stock;

        [ObservableProperty]
        private DateOnly shelfLife;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private decimal price;

        [ObservableProperty]
        private string errorMessage;

        [ObservableProperty]
        private string message;

        public NewProductViewModel(IProductRepository productRepository)
        {
            _productRepository = productRepository;
            ShelfLife = DateOnly.FromDateTime(DateTime.Now);
        }

        [RelayCommand]
        public  async Task AddProduct()
        {
            ErrorMessage = string.Empty;
            Message = string.Empty;

            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Vul een productnaam in.";
                return;
            }

            if (Price <= 0)
            {
                ErrorMessage = "Prijs moet hoger zijn dan 0, we geven hier niets gratis weg!";
                return;
            }

            if (Stock <= 0)
            {
                ErrorMessage = "Voorraad moet groter zijn dan 0.";
                return;
            }

            Product product = new Product(0, Name, Stock, ShelfLife, Price);

            _productRepository.Add(product);
            MessagingCenter.Send(this, "ProductAdded", product);

            Message = "Product succesvol toegevoegd!";

        }
    }
}