using ECommerce.Application;
using ECommerce.Application.IRepository;
using ECommerce.Domain.Products;
using ECommerce.Infrastructure.Contexts;
using ECommerce.Infrastructure.Repositories;


namespace ECommerce.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext context;
        public IProductRepository products;
        public ICategoryRepository categories;
        public IGenderRepository genders;
        private IDiscountRepository discounts;
        private IColorRepository colors;
        private ISizeRepository sizes;
        private IRefreshTokenRepository refreshTokens;
        private ICartRepository carts;
        private IRepository<ProductVariant> productVariants;
        public UnitOfWork(ApplicationDbContext context)
        {
            this.context = context;
        }
        public IProductRepository Products => products ??= new ProductRepository(context);

        public ICategoryRepository Categories => categories ??= new CategoryRepository(context);

        public IGenderRepository Genders => genders ??= new GenderRepository(context);

        public IDiscountRepository Discounts => discounts ??= new DiscountRepository(context);
        public IColorRepository Colors => colors ??= new ColorRepository(context);
        public ISizeRepository Sizes => sizes ??= new SizeRepository(context);
        public IRefreshTokenRepository RefreshTokens => refreshTokens ??= new RefreshTokenRepository(context);
        public ICartRepository Carts => carts ??= new CartRepository(context);

        public IRepository<ProductVariant> ProductVariants => productVariants ??= new Repository<ProductVariant>(context);

        public Task<int> SaveChangesAsync()
            => context.SaveChangesAsync();
    }
}
