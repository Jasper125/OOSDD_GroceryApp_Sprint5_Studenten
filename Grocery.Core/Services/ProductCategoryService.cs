using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grocery.Core.Services
{
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly IProductCategoryRepository repository;

        public ProductCategoryService(IProductCategoryRepository repository)
        {
            this.repository = repository;
        }

        public List<Product> GetProductsInCategory(int categoryId)
            => repository.GetProductsInCategory(categoryId);

        public List<Product> GetProductsNotInCategory(int categoryId, string? filter = null)
            => repository.GetProductsNotInCategory(categoryId, filter);

        public void AddProductToCategory(int categoryId, int productId)
            => repository.AddProductToCategory(categoryId, productId);

        public void RemoveProductFromCategory(int categoryId, int productId)
            => repository.RemoveProductFromCategory(categoryId, productId);
    }
}
