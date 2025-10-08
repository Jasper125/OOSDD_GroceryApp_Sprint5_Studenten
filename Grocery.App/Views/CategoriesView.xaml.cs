using Grocery.App.ViewModels;
using Grocery.Core.Models;

namespace Grocery.App.Views;

public partial class CategoriesView : ContentPage
{
    public CategoriesView(CategoriesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;  // cruciaal — zonder dit geen data zichtbaar
    }

    private async void OnCategorySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Category category)
        {
            await Shell.Current.GoToAsync(nameof(ProductCategoriesView),
                new Dictionary<string, object> { { "category", category } });
        }
    }
}
