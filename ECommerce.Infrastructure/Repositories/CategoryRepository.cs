using ECommerce.Application.IRepository;
using ECommerce.Domain.Products;
using ECommerce.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context):base(context) 
        { 
             
        } 


        public async Task<IReadOnlyList<Category>> GetChildrenAsync(int parentId)
            =>await dbSet.Include(c=>c.Subcategories).Where(c=>c.ParentCategoryId == parentId).ToListAsync();

        public async Task<IReadOnlySet<int>> GetDescendantIdsAsync(int categoryId)
        {
            var allCategories = await dbSet
            .Select(c => new { c.Id, c.ParentCategoryId })
            .ToListAsync();

            var result = new HashSet<int>();
            var queue = new Queue<int>();

            queue.Enqueue(categoryId);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                result.Add(current); // traverse parent

                IEnumerable<int> children = allCategories
                    .Where(c => c.ParentCategoryId == current)
                    .Select(c => c.Id);

                foreach (var child in children)
                    queue.Enqueue(child);
            }

            return result;
        }

        public async Task<IReadOnlyList<Category>> GetRootCategoriesAsync()
            =>await dbSet.Include(c=>c.Subcategories).Where(c=>c.ParentCategoryId==null).ToListAsync();

        public async Task<IReadOnlyList<Category>> GetRootCategoriesWithSubCategoriesAsync()
        {
            IReadOnlyList<Category> categories = await GetAllAsync();

            var lookup = categories.ToDictionary(c => c.Id);

            foreach (var category in categories)
            {
                if (category.ParentCategoryId != null &&
                    lookup.TryGetValue(category.ParentCategoryId.Value, out Category? parent))
                {
                    parent.Subcategories.Add(category);
                }
            }

            return categories.Where(c => c.ParentCategoryId == null).ToList();
        }

        public async Task<Category?> GetWithFullDetailsAsync(int id)
            => await dbSet.Include(c=>c.Subcategories).FirstOrDefaultAsync(c=>c.Id == id);

        public async Task<bool> HasProductsAsync(int CategoryId)
            =>await dbSet.AnyAsync(c => c.Products.Any(p => p.CategoryId == CategoryId));

        public async Task<bool> IsExistAsync(int CategoryId)
             => await dbSet.AnyAsync(c => c.Id == CategoryId);

        public async Task<bool> IsLeafAsync(int CategoryId)
            => !await dbSet.AnyAsync(c=>c.ParentCategoryId == CategoryId);
    }
}
