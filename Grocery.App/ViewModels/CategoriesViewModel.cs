using CommunityToolkit.Mvvm.ComponentModel;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.ObjectModel;

namespace Grocery.App.ViewModels
{
    public partial class CategoriesViewModel : ObservableObject
    {
        private readonly ICategoryService categoryService;

        public ObservableCollection<Category> Categories { get; } = new();

        public CategoriesViewModel(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
            Load();
        }

        private void Load()
        {
            Categories.Clear();
            foreach (var c in categoryService.GetAll())
                Categories.Add(c);
        }
    }
}
