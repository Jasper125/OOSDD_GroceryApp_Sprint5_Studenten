using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly List<Category> categories = new()
        {
            new Category(1, "Zuivel"),
            new Category(2, "Bakkerij"),
            new Category(3, "Ontbijtgranen")
        };

        public List<Category> GetAll() => categories;

        public Category? Get(int id) => categories.FirstOrDefault(c => c.Id == id);
    }
}
