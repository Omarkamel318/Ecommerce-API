using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Application.IServices.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountsController : ControllerBase
    {
        private readonly IDiscountService _discountService;

        public DiscountsController(IDiscountService discountService)
        {
            _discountService = discountService;
        }

        [HttpGet]
        public async Task<ActionResult<APIResponse<IReadOnlyList<DiscountResponse>>>> GetAll()
        {
            IReadOnlyList<DiscountResponse> result = await _discountService.GetAllAsync();
            return Ok(APIResponse<IReadOnlyList<DiscountResponse>>.Ok(result));
        }

        [HttpGet("active")]
        public async Task<ActionResult<APIResponse<IReadOnlyList<DiscountResponse>>>> GetActive()
        {
            IReadOnlyList<DiscountResponse> result = await _discountService.GetActiveAsync();
            return Ok(APIResponse<IReadOnlyList<DiscountResponse>>.Ok(result));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<APIResponse<DiscountResponse>>> GetById(int id)
        {
            DiscountResponse result = await _discountService.GetByIdAsync(id);
            return Ok(APIResponse<DiscountResponse>.Ok(result));
        }

        [HttpGet("{id}/products")]
        public async Task<ActionResult<APIResponse<DiscountWithProductsResponse>>> GetByIdWithProducts(int id)
        {
            DiscountWithProductsResponse result = await _discountService.GetByIdWithProductsAsync(id);
            return Ok(APIResponse<DiscountWithProductsResponse>.Ok(result));
        }

        [HttpPost]
        public async Task<ActionResult<APIResponse<DiscountResponse>>> Create([FromBody] DiscountRequest request)
        {
            DiscountResponse result = await _discountService.CreateAsync(request);
            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                APIResponse<DiscountResponse>.Ok(result, "Discount created successfully."));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<APIResponse<DiscountResponse>>> Update(int id, [FromBody] DiscountRequest request)
        {
            DiscountResponse result = await _discountService.UpdateAsync(id, request);
            return Ok(APIResponse<DiscountResponse>.Ok(result));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<APIResponse<string>>> Delete(int id)
        {
            await _discountService.DeleteAsync(id);
            return Ok(APIResponse<string>.Ok("Discount deleted successfully."));
        }

        [HttpPatch("{id}/toggle-active")]
        public async Task<ActionResult<APIResponse<DiscountResponse>>> ToggleActive(int id)
        {
            DiscountResponse result = await _discountService.ToggleActiveAsync(id);
            return Ok(APIResponse<DiscountResponse>.Ok(result, "Discount status updated successfully."));
        }
    }
}
