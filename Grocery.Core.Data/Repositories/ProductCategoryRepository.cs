using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Data.Repositories
{
    public class ProductCategoryRepository : IProductCategoryRepository
    {
        private readonly IProductRepository productRepo;
        private readonly List<ProductCategory> productCategories = new();

        public ProductCategoryRepository(IProductRepository productRepo)
        {
            this.productRepo = productRepo;

            // Seed-data: koppel enkele producten aan categorieën
            // 1 = Zuivel, 2 = Bakkerij, 3 = Ontbijtgranen
            productCategories.Add(new ProductCategory(1, "Relatie", 1, 1)); // Melk → Zuivel
            productCategories.Add(new ProductCategory(2, "Relatie", 2, 1)); // Kaas → Zuivel
            productCategories.Add(new ProductCategory(3, "Relatie", 3, 2)); // Brood → Bakkerij
            productCategories.Add(new ProductCategory(4, "Relatie", 4, 3)); // Cornflakes → Ontbijtgranen
        }

        public List<Product> GetProductsInCategory(int categoryId)
        {
            var productIds = productCategories
                .Where(pc => pc.CategoryId == categoryId)
                .Select(pc => pc.ProductId)
                .ToList();

            return productRepo.GetAll()
                .Where(p => productIds.Contains(p.Id))
                .ToList();
        }

        public List<Product> GetProductsNotInCategory(int categoryId, string? filter = null)
        {
            var inCategory = GetProductsInCategory(categoryId).Select(p => p.Id).ToHashSet();
            var available = productRepo.GetAll().Where(p => !inCategory.Contains(p.Id));

            if (!string.IsNullOrWhiteSpace(filter))
                available = available.Where(p => p.Name.Contains(filter, System.StringComparison.OrdinalIgnoreCase));

            return available.ToList();
        }

        public void AddProductToCategory(int categoryId, int productId)
        {
            if (!productCategories.Any(pc => pc.CategoryId == categoryId && pc.ProductId == productId))
            {
                productCategories.Add(new ProductCategory(productCategories.Count + 1, "Relatie", productId, categoryId));
            }
        }

        public void RemoveProductFromCategory(int categoryId, int productId)
        {
            var item = productCategories
                .FirstOrDefault(pc => pc.CategoryId == categoryId && pc.ProductId == productId);

            if (item != null)
                productCategories.Remove(item);
        }
    }
}
