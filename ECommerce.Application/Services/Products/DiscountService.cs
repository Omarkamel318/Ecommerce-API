using AutoMapper;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Application.IServices.Products;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services.Products
{
    public class DiscountService : IDiscountService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public DiscountService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }
        public async Task<IReadOnlyList<DiscountResponse>> GetActiveAsync()
        {
            IReadOnlyList<Discount> discounts =await _uow.Discounts.GetActiveDiscountsAsync();
            return _mapper.Map<IReadOnlyList<DiscountResponse>>(discounts);
        }

        public async Task<IReadOnlyList<DiscountResponse>> GetAllAsync()
        {
            IReadOnlyList<Discount> discounts = await _uow.Discounts.GetAllAsync();
            return _mapper.Map<IReadOnlyList<DiscountResponse>>(discounts);
        }

        public async Task<DiscountResponse> GetByIdAsync(int id)
        {
            Discount? discount = await _uow.Discounts.GetAsync(id);
            return _mapper.Map<DiscountResponse>(discount);
        }

        public async Task<DiscountWithProductsResponse> GetByIdWithProductsAsync(int id)
        {
            Discount? discount = await _uow.Discounts.GetWithProductsAsync(id);
            return _mapper.Map<DiscountWithProductsResponse>(discount);
        }

        public async Task<DiscountResponse> CreateAsync(DiscountRequest request)
        { 
            if (!Enum.TryParse<DiscountType>(request.Type, out var discountType))
                throw new BusinessException($"Invalid discount type: {request.Type}");

            Discount discount = new Discount
            {
                Name = request.Name,
                Description = request.Description,
                DiscountType = discountType,
                Value = request.Value,
                MaxDiscountAmount = request.MaxDiscountAmount,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                IsActive = true
            };

            await _uow.Discounts.AddAsync(discount);
            await _uow.SaveChangesAsync();

            return _mapper.Map<DiscountResponse>(discount);
        }

        public async Task<DiscountResponse> UpdateAsync(int id, DiscountRequest request)
        {
            Discount discount = await _uow.Discounts.GetAsync(id)
              ?? throw new NotFoundException(nameof(Discount), id);

            if (!Enum.TryParse<DiscountType>(request.Type, out var discountType))
                throw new BusinessException($"Invalid discount type: {request.Type}");

            discount.Name = request.Name;
            discount.Description = request.Description;
            discount.DiscountType = discountType;
            discount.Value = request.Value;
            discount.MaxDiscountAmount = request.MaxDiscountAmount;
            discount.StartDate = request.StartDate;
            discount.EndDate = request.EndDate;

            await _uow.SaveChangesAsync();

            return _mapper.Map<DiscountResponse>(discount);
        }

        public async Task DeleteAsync(int id)
        {
            Discount discount = await _uow.Discounts.GetAsync(id)
                ?? throw new NotFoundException(nameof(Discount), id);

            _uow.Discounts.Remove(discount);
            await _uow.SaveChangesAsync(); 
        }

        public async Task<DiscountResponse> ToggleActiveAsync(int id)
        {
            Discount? discount = await _uow.Discounts.GetAsync(id)
                ??  throw new NotFoundException(nameof(Discount), id);

            discount.IsActive = !discount.IsActive;
            await _uow.SaveChangesAsync();

            return _mapper.Map<DiscountResponse>(discount);
        }
    }
}
