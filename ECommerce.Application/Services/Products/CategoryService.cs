using AutoMapper;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Application.IServices;
using ECommerce.Application.IServices.Products;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services.Products
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IImageService _imageService;

        public CategoryService(IUnitOfWork uow, IMapper mapper, IImageService imageService)
        {
            _uow = uow;
            _mapper = mapper;
            _imageService = imageService;
        }

        public async Task<CategoryDetailsResponse> CreateAsync(CategoryRequest request)
        {
            // 1. Validate parent exists if provided
            if (request.ParentCategoryId.HasValue)
            {
                bool parentExists = await _uow.Categories
                    .IsExistAsync(request.ParentCategoryId.Value);

                if (!parentExists)
                    throw new NotFoundException(
                        "Parent category", request.ParentCategoryId.Value);

                bool hasProducts = await _uow.Categories.HasProductsAsync(request.ParentCategoryId.Value);
                if (hasProducts)
                    throw new BusinessException(
                        $"Can't create category that has parent contains products");
            }

            // 2. Create category
            Category category = new Category
            {
                Name = request.Name,
                Description = request.Description,
                ParentCategoryId = request.ParentCategoryId
            };

            await _uow.Categories.AddAsync(category);
            await _uow.SaveChangesAsync();
            // category.Id now populated

            // 3. Save image if provided
            if (request.Image is not null)
            {
                category.ImgUrl = await _imageService.SaveImageAsync(
                    request.Image,
                    folder: $"categories/{category.Id}");

                await _uow.SaveChangesAsync();
            }

            return await GetByIdAsync(category.Id);
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _uow.Categories.GetWithFullDetailsAsync(id)
            ?? throw new NotFoundException(nameof(Category), id);

            // 1. Block if has subcategories
            if (category.Subcategories.Any())
                throw new BusinessException(
                    $"Cannot delete '{category.Name}' because it has " +
                    $"subcategories. Delete subcategories first.");

            // 2. Block if products are assigned to this category
            bool hasProducts = await _uow.Categories.HasProductsAsync(id);
            if (hasProducts)
                throw new BusinessException(
                    $"Cannot delete '{category.Name}' because products " +
                    $"are assigned to it. Remove or reassign them first.");

            // 3. Delete image from disk
            if (category.ImgUrl is not null)
                _imageService.DeleteImage(category.ImgUrl);

            _uow.Categories.Remove(category);
            await _uow.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync()
        {
            IReadOnlyList<Category> categories = await _uow.Categories.GetRootCategoriesWithSubCategoriesAsync();
            return  _mapper.Map<IReadOnlyList<CategoryResponse>>(categories);
        }


        public async Task<CategoryDetailsResponse> GetByIdAsync(int id)
        {
            var category = await _uow.Categories.GetWithFullDetailsAsync(id)
                ?? throw new NotFoundException(nameof(Category), id);

            return _mapper.Map<CategoryDetailsResponse>(category);
        }

        public async Task<IReadOnlyList<CategoryDetailsResponse>> GetChildrenAsync(int parentId)
        {
            _ = await _uow.Categories.GetAsync(parentId)
                 ?? throw new NotFoundException(nameof(Category), parentId);

            IReadOnlyList<Category> children = await _uow.Categories.GetChildrenAsync(parentId);
            return _mapper.Map<IReadOnlyList<CategoryDetailsResponse>>(children);
        }

        public async Task<IReadOnlyList<CategoryDetailsResponse>> GetRootCategoriesAsync()
        {
            IReadOnlyList<Category> categories = await _uow.Categories.GetRootCategoriesAsync();
            return _mapper.Map<IReadOnlyList<CategoryDetailsResponse>>(categories);
        }

        public async Task<CategoryDetailsResponse> UpdateAsync(int id, CategoryRequest request)
        {
            var category = await _uow.Categories.GetAsync(id)
                 ?? throw new NotFoundException(nameof(Category), id);

            // 1. Guard: cannot be its own parent
            if (request.ParentCategoryId.HasValue &&
                request.ParentCategoryId.Value == id)
                throw new BusinessException(
                    "A category cannot be its own parent.");

            // 2. Guard: cannot set a descendant as parent — circular hierarchy
            if (request.ParentCategoryId.HasValue)
            {
                bool hasProducts = await _uow.Categories.HasProductsAsync(request.ParentCategoryId.Value);
                if (hasProducts)
                    throw new BusinessException(
                        $"category can't has parent that contains products");

                IReadOnlySet<int> descendantIds = await _uow.Categories
                    .GetDescendantIdsAsync(id);

                if (descendantIds.Contains(request.ParentCategoryId.Value))
                    throw new BusinessException(
                        "Cannot set a subcategory as the parent " +
                        "— this would create a circular hierarchy.");

                var parentExists = await _uow.Categories
                    .IsExistAsync(request.ParentCategoryId.Value);

                if (!parentExists)
                    throw new NotFoundException(
                        "Parent category", request.ParentCategoryId.Value);
            }

            // 3. Replace image if new one provided
            if (request.Image is not null)
            {
                if (category.ImgUrl is not null)
                    _imageService.DeleteImage(category.ImgUrl);

                category.ImgUrl = await _imageService.SaveImageAsync(
                    request.Image,
                    folder: $"categories/{id}");
            }

            // 4. Update fields
            category.Name = request.Name;
            category.Description = request.Description;
            category.ParentCategoryId = request.ParentCategoryId;

            _uow.Categories.Update(category);
            await _uow.SaveChangesAsync();

            return await GetByIdAsync(id);
        }
    }
}