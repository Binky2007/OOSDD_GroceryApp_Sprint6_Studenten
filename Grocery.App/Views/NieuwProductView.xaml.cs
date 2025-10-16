using Grocery.App.ViewModels;
using Grocery.Core.Interfaces.Repositories;

namespace Grocery.App.Views
{
    public partial class NewProductView : ContentPage
    {
        public NewProductView(IProductRepository productRepository)
        {
            InitializeComponent();
            BindingContext = new NewProductViewModel(productRepository);
        }
    }
}