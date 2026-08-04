using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Application.IServices.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public async Task<ActionResult<APIResponse<PagedResponse<ProductSummaryResponse>>>> GetAll([FromQuery] ProductsFilterRequest filter)
        {
            PagedResponse<ProductSummaryResponse> result = await _productService.GetAllAsync(filter);
            return Ok(APIResponse<PagedResponse<ProductSummaryResponse>>.Ok(result));
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<APIResponse<ProductDetailResponse>>> GetById(int id)
        {
            ProductDetailResponse result = await _productService.GetByIdAsync(id);
            return Ok(APIResponse<ProductDetailResponse>.Ok(result));
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<APIResponse<ProductDetailResponse>>> Create([FromForm] ProductRequest request)
        {
            ProductDetailResponse result = await _productService.CreateAsync(request);
            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                APIResponse<ProductDetailResponse>.Ok(result, "Product created successfully."));
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<APIResponse<ProductDetailResponse>>> Update(int id, [FromForm] ProductRequest request)
        {
            ProductDetailResponse result = await _productService.UpdateAsync(id, request);
            return Ok(APIResponse<ProductDetailResponse>.Ok(result));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<APIResponse<string>>> Delete(int id)
        {
            await _productService.DeleteAsync(id);
            return Ok(APIResponse<string>.Ok("Product deleted successfully."));
        }
    }
}
