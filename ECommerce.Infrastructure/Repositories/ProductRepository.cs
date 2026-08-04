using ECommerce.Application.DTOs.Requestes.Products;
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
    public class ProductRepository : Repository<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext context):base(context) 
        {
            
        }

        public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(ProductsFiltersParammeters parameters)
        {
            var query = dbSet.Include(p => p.Category)
                     .Include(p => p.Gender)
                     .Include(p => p.Discount)
                     .Include(p => p.ProductColors)
                           .ThenInclude(pc => pc.Color)
                     .Include(p => p.ProductColors)
                           .ThenInclude(pc => pc.Images.Where(i => i.IsPrimary))
                     .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            {
                query = query.Where(p => p.Name.Contains(parameters.SearchTerm)
                                          ||
                        p.Description.Contains(parameters.SearchTerm));
            }

            if (parameters.CategoryIds.Count > 0)
            {
                query = query.Where(p => parameters.CategoryIds.Contains(p.CategoryId));
            }

            if (parameters.GenderId.HasValue)
            {
                query = query.Where(p => p.GenderId == parameters.GenderId.Value);
            }

            if (parameters.MinPrice.HasValue)
            {
                query = query.Where(p => p.Price >= parameters.MinPrice.Value);
            }

            if (parameters.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= parameters.MaxPrice.Value);
            }

            query = parameters.SortBy?.ToLower()  switch 
            {
                        "price" => parameters.Ascending ? query.OrderBy(p => p.Price) : query.OrderByDescending(p=>p.Price),
                        "name" => parameters.Ascending ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name),
                        _ => query.OrderByDescending(p => p.CreatedAt)
            };

            int totalCount = await query.CountAsync();

            IReadOnlyList<Product> items = await query
                        .Skip((parameters.Page - 1) * parameters.PageSize)
                        .Take(parameters.PageSize).ToListAsync();

            return (items,totalCount);


        }

        public async Task<Product?> GetWithDetailsAsync(int id)
            => await dbSet.Include(p => p.Category)
                           .Include(p => p.Gender)
                            .Include(p => p.ProductColors)
                                .ThenInclude(pc => pc.Color)
                            .Include(p=>p.Discount)
                            .Include(p => p.ProductColors)
                                .ThenInclude(pc => pc.Images.OrderBy(i=>i.DisplayOrder))
                            .Include(p => p.ProductColors)
                                .ThenInclude(pc => pc.ProductVariants.OrderBy(v=>v.Size.SortOrder))
                                    .ThenInclude(pv => pv.Size)
                            .FirstOrDefaultAsync(p => p.Id == id);

         
    }
}
