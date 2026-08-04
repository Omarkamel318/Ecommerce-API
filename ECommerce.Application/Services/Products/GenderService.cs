using AutoMapper;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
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
    public class GenderService : IGenderService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GenderService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<GenderResponse> CreateAsync(GenderRequest request)
        {
            Gender gender = new()
            {
                Name = request.Name,
            };
            await _uow.Genders.AddAsync(gender);
            await _uow.SaveChangesAsync();

            return _mapper.Map<GenderResponse>(gender);
        }

        public async Task DeleteAsync(int id)
        {
            Gender gender = await _uow.Genders.GetAsync(id) 
                ?? throw new NotFoundException(nameof(Gender),id);

            _uow.Genders.Remove(gender);
            await _uow.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<GenderResponse>> GetAllAsync()
        {
            IReadOnlyList<Gender> genders = await _uow.Genders.GetAllAsync();

            return _mapper.Map<IReadOnlyList<GenderResponse>>(genders);
        }

        public async Task<GenderResponse> GetByIdAsync(int id)
        {
            Gender gender = await _uow.Genders.GetAsync(id)
                ?? throw new NotFoundException(nameof(Gender),id);

            return _mapper.Map<GenderResponse>(gender);
        }
    }
}
