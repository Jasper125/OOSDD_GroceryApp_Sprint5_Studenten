using CommunityToolkit.Mvvm.ComponentModel;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Grocery.App.ViewModels
{
    // ViewModel voor de pagina ProductCategoriesView
    // Ontvangt de geselecteerde categorie via MAUI Shell navigation
    public partial class ProductCategoriesViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IProductCategoryService service;
        private Category? selectedCategory;

        public ObservableCollection<Product> InCategory { get; } = new();
        public ObservableCollection<Product> Available { get; } = new();

        [ObservableProperty]
        private string filter = string.Empty;

        public ICommand AddCommand { get; }
        public ICommand RemoveCommand { get; }

        public ProductCategoriesViewModel(IProductCategoryService service)
        {
            this.service = service;
            AddCommand = new Command<Product>(AddProduct);
            RemoveCommand = new Command<Product>(RemoveProduct);
        }

        // Wordt automatisch aangeroepen door Shell wanneer je navigeert met query parameters
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("category", out var obj) && obj is Category c)
            {
                selectedCategory = c;
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            if (selectedCategory == null)
                return;

            InCategory.Clear();
            Available.Clear();

            foreach (var p in service.GetProductsInCategory(selectedCategory.Id))
                InCategory.Add(p);

            foreach (var p in service.GetProductsNotInCategory(selectedCategory.Id, Filter))
                Available.Add(p);
        }

        private void AddProduct(Product? product)
        {
            if (product == null || selectedCategory == null)
                return;

            service.AddProductToCategory(selectedCategory.Id, product.Id);
            LoadProducts();
        }

        private void RemoveProduct(Product? product)
        {
            if (product == null || selectedCategory == null)
                return;

            service.RemoveProductFromCategory(selectedCategory.Id, product.Id);
            LoadProducts();
        }
    }
}
