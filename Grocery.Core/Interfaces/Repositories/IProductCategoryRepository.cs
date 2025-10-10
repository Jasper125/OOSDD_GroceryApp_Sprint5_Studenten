using Grocery.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Grocery.Core.Interfaces.Repositories
{
    public interface IProductCategoryRepository
    {
        List<Product> GetProductsInCategory(int categoryId);
        List<Product> GetProductsNotInCategory(int categoryId, string? filter = null);
        void AddProductToCategory(int categoryId, int productId);
        void RemoveProductFromCategory(int categoryId, int productId);
    }
}
