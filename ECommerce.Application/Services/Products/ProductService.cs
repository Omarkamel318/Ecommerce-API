using AutoMapper;
using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Application.IServices;
using ECommerce.Application.IServices.Products;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Products;


namespace ECommerce.Application.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        private readonly IImageService _imageService;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork uow, IImageService imageService, IMapper mapper)
        {
            _uow = uow;
            _imageService = imageService;
            _mapper = mapper;
        }
        public async Task<PagedResponse<ProductSummaryResponse>> GetAllAsync(ProductsFilterRequest filter)
        {
            ProductsFiltersParammeters parameters = new ProductsFiltersParammeters
            {
                Page = filter.Page,
                PageSize = filter.PageSize,
                SearchTerm = filter.SearchTerm,
                GenderId = filter.GenderId,
                MinPrice = filter.MinPrice,
                MaxPrice = filter.MaxPrice,
                SortBy = filter.SortBy,
                Ascending = filter.Ascending
            };

            if (filter.CategoryId.HasValue)
            {
                IReadOnlySet<int> descendantIds = await _uow.Categories.GetDescendantIdsAsync(filter.CategoryId.Value);
                parameters.CategoryIds = descendantIds.ToList();
            }

            (IReadOnlyList<Product> items, int totalCount) = await _uow.Products.GetPagedAsync(parameters);

            return new PagedResponse<ProductSummaryResponse>
            {
                Items = _mapper.Map<IReadOnlyList<ProductSummaryResponse>>(items),
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };

        }

        public async Task<ProductDetailResponse> GetByIdAsync(int id)
        {
            var product = await _uow.Products.GetWithDetailsAsync(id)
                ?? throw new NotFoundException(nameof(Product), id);

            return _mapper.Map<ProductDetailResponse>(product);
        }

        public async Task<ProductDetailResponse> CreateAsync(ProductRequest request)
        {

            await ValidateProductRequestAsync(request);

            Product product = _mapper.Map<Product>(request);

            #region Old
            //foreach (ProductColorRequest colorRequest in request.Colors)
            //{
            //    ProductColor productColor = new ProductColor { ColorId = colorRequest.ColorId };

            //    foreach (ProductVariantRequest productVariantRequest in colorRequest.ProductVariants)
            //    {
            //        productColor.ProductVariants.Add(new ProductVariant
            //        {
            //            SizeId = productVariantRequest.SizeId,
            //        });
            //    }

            //    product.ProductColors.Add(productColor);
            //} 
            #endregion
            //SetColors(product, request.Colors);

            await _uow.Products.AddAsync(product);
            await _uow.SaveChangesAsync();

            foreach (var colorRequest in request.Colors)
            {
                if (colorRequest.Images.Count == 0)
                    continue;

                ProductColor productColor = product.ProductColors.First(pc => pc.ColorId == colorRequest.ColorId);

                NormalizePrimaryImage(colorRequest.Images);

                foreach (ProductImageRequest imageRequest in colorRequest.Images)
                {
                    string url = await _imageService.SaveImageAsync(
                        imageRequest.Image,
                        $"products/{product.Id}/colors/{productColor.Id}");


                    productColor.Images.Add(new ProductImage
                    {
                        ImageUrl = url,
                        IsPrimary = imageRequest.IsPrimary,
                        DisplayOrder = imageRequest.DisplayOrder
                    });

                }
            }

            await _uow.SaveChangesAsync();

            return await GetByIdAsync(product.Id);
        }

        public async Task<ProductDetailResponse> UpdateAsync(int id, ProductRequest request)
        {
            var product = await _uow.Products.GetWithDetailsAsync(id)
                ?? throw new NotFoundException(nameof(Product), id);

            #region Old
            //if (request.CategoryId != product.CategoryId)
            //{
            //    if (await _uow.Categories.GetAsync(request.CategoryId) is null)
            //        throw new NotFoundException(nameof(Category), request.CategoryId);

            //    if (!await _uow.Categories.IsLeafAsync(request.CategoryId))
            //        throw new BusinessException("Products can only be assigned to leaf categories.");
            //}

            //if (request.GenderId != product.GenderId
            //    && request.GenderId.HasValue
            //    && await _uow.Genders.GetAsync(request.GenderId.Value) is null)
            //    throw new NotFoundException(nameof(Gender), request.GenderId.Value); 
            #endregion

            await ValidateProductRequestAsync(request);

            product.Name = request.Name;
            product.Description = request.Description;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;
            product.GenderId = request.GenderId;
            product.DiscountId = request.DiscountId;

            HashSet<int> requestedColorIds = request.Colors.Select(c => c.ColorId).ToHashSet();
            HashSet<int> existingColorsIds = product.ProductColors.Select(c => c.ColorId).ToHashSet();

            //*************************** for remove ***********************************
            List<ProductColor> toRemoveColors = product.ProductColors.Where(pc => !requestedColorIds.Contains(pc.ColorId)).ToList();

            foreach (ProductColor color in toRemoveColors)
            {
                _imageService.DeleteFolder($"products/{product.Id}/colors/{color.Id}");
                product.ProductColors.Remove(color);
            }

            //*********************** for add ***********************************************
            List<ProductColorRequest> toAddedColors = request.Colors.Where(c => !existingColorsIds.Contains(c.ColorId)).ToList();
            SetColors(product, toAddedColors);

            //************************* for Update *******************************************
            List<ProductColorRequest> toUpdatedColors = request.Colors.Where(c => existingColorsIds.Contains(c.ColorId)).ToList();

            foreach (ProductColorRequest colorRequest in toUpdatedColors)
            {
                ProductColor? productColor = product.ProductColors.FirstOrDefault(pc => pc.ColorId == colorRequest.ColorId);

                HashSet<int> requestedVariantIds = colorRequest.ProductVariants.Select(pv => pv.SizeId).ToHashSet();
                HashSet<int> existingVariantIds = productColor.ProductVariants.Select(pv => pv.SizeId).ToHashSet();

                List<ProductVariant> toRemoveVariants = productColor.ProductVariants.Where(pv => !requestedVariantIds.Contains(pv.SizeId)).ToList();
                List<ProductVariantRequest> toAddedVariants = colorRequest.ProductVariants.Where(pv => !existingVariantIds.Contains(pv.SizeId)).ToList();

                foreach (ProductVariantRequest variant in toAddedVariants)
                {
                    ProductVariant productVariant = new()
                    {
                        SizeId = variant.SizeId,
                        StockQty = 0
                    };
                    productColor.ProductVariants.Add(productVariant);
                }

                foreach (ProductVariant variant in toRemoveVariants)
                {
                    if (variant.StockQty > 0)
                    {
                        throw new BusinessException($"Can't Removes {variant.Size.Name} Size because it instock");
                    }
                    productColor.ProductVariants.Remove(variant);
                }
            }
            await _uow.SaveChangesAsync();

            foreach (ProductColorRequest colorRequest in toAddedColors)
            {
                ProductColor? productColor = product.ProductColors.FirstOrDefault(pc => pc.ColorId == colorRequest.ColorId);

                NormalizePrimaryImage(colorRequest.Images);

                foreach (ProductImageRequest img in colorRequest.Images)
                {
                    ProductImage productImage = new()
                    {
                        ImageUrl = await _imageService.SaveImageAsync(
                        img.Image,
                        $"products/{product.Id}/colors/{productColor?.Id}"),
                        DisplayOrder = img.DisplayOrder,
                        IsPrimary = img.IsPrimary
                    };
                    productColor?.Images.Add(productImage);


                }
            }

            foreach (ProductColorRequest colorRequest in toUpdatedColors)
            {
                if (colorRequest.Images.Count == 0)
                    continue;

                ProductColor? productColor = product.ProductColors.FirstOrDefault(pc => pc.ColorId == colorRequest.ColorId);

                NormalizePrimaryImage(colorRequest.Images);

                foreach (ProductImage image in productColor.Images.ToList())
                {
                    _imageService.DeleteImage(image.ImageUrl);
                    productColor.Images.Remove(image);
                }

                foreach (ProductImageRequest img in colorRequest.Images)
                {
                    ProductImage productImage = new()
                    {
                        ImageUrl = await _imageService.SaveImageAsync(
                        img.Image,
                        $"products/{product.Id}/colors/{productColor?.Id}"),
                        DisplayOrder = img.DisplayOrder,
                        IsPrimary = img.IsPrimary
                    };
                    productColor?.Images.Add(productImage);


                }

            }
            await _uow.SaveChangesAsync();

            return await GetByIdAsync(product.Id);
        }

        public async Task DeleteAsync(int id)
        {
            Product product = await _uow.Products.GetAsync(id)
                    ?? throw new NotFoundException(nameof(Product), id);

            _imageService.DeleteFolder($"products/{product.Id}");
            _uow.Products.Remove(product);
            await _uow.SaveChangesAsync();
        }

        private void SetColors(Product product, IReadOnlyList<ProductColorRequest> colorsRequest)
        {
            foreach (ProductColorRequest colorRequest in colorsRequest)
            {
                ProductColor productColor = new()
                {
                    ColorId = colorRequest.ColorId
                };

                foreach (ProductVariantRequest variantRequest in colorRequest.ProductVariants)
                {
                    ProductVariant productVariant = new()
                    {
                        SizeId = variantRequest.SizeId
                    };
                    productColor.ProductVariants.Add(productVariant);
                }
                product.ProductColors.Add(productColor);
            }
        }

        private static void NormalizePrimaryImage(IReadOnlyList<ProductImageRequest> images)
        {
            if (images.Count == 0)
                return;

            List<ProductImageRequest> primaryImages = images.Where(i => i.IsPrimary).ToList();

            if (primaryImages.Count == 1)
                return; 

            foreach (ProductImageRequest image in images)
                image.IsPrimary = false;

            images.OrderBy(i=>i.DisplayOrder).FirstOrDefault().IsPrimary = true;
        }

        private async Task ValidateProductRequestAsync(ProductRequest request)
        {
            if (await _uow.Categories.GetAsync(request.CategoryId) is null)
                throw new NotFoundException(nameof(Category), request.CategoryId);

            if (!await _uow.Categories.IsLeafAsync(request.CategoryId))
                throw new BusinessException("Products can only be assigned to leaf categories.");

            if (request.GenderId.HasValue && await _uow.Genders.GetAsync(request.GenderId.Value) is null)
                throw new NotFoundException(nameof(Gender), request.GenderId.Value);

            if (!request.Colors.Any())
                throw new BusinessException("A product must have at least one color.");

            List<int> requestedColorIds = request.Colors.Select(c => c.ColorId).ToList();

            if (!await _uow.Colors.AllExistAsync(requestedColorIds))
                throw new NotFoundException("One or more selected colors do not exist.");

            List<int> requestedSizeIds = request.Colors.SelectMany(c => c.ProductVariants.Select(v => v.SizeId)).ToList();
            if (!await _uow.Sizes.AllExistAsync(requestedSizeIds))
                throw new NotFoundException("One or more selected sizes do not exist.");
        }

    }
}
