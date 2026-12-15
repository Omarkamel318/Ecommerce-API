using ECommerce.Application.IRepository;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application
{
    public interface IUnitOfWork
    {
        public IProductRepository Products { get;}
        public IRepository<ProductVariant> ProductVariants { get;}
        public ICategoryRepository Categories { get;}
        public IGenderRepository Genders { get;}
        public IDiscountRepository Discounts { get;}
        public IColorRepository Colors { get;}
        public ISizeRepository Sizes { get;}
        public IRefreshTokenRepository RefreshTokens { get;}
        public ICartRepository Carts { get;}
        public Task<int> SaveChangesAsync();
    }
}
