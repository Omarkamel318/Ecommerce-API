using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Application.IServices.Products;
using ECommerce.Application.Services.Products;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<ActionResult<APIResponse<IReadOnlyList<CategoryResponse>>>> GetAll()
        {
            IReadOnlyList<CategoryResponse> result= await _categoryService.GetAllAsync();
            return Ok(APIResponse<IReadOnlyList<CategoryResponse>>.Ok(result));
        }


        [HttpGet("roots")]
        public async Task<ActionResult<APIResponse<IReadOnlyList<CategoryDetailsResponse>>>> GetRoots()
        {
            IReadOnlyList<CategoryDetailsResponse> result = await _categoryService.GetRootCategoriesAsync();
            return Ok(APIResponse<IReadOnlyList<CategoryDetailsResponse>>.Ok(result));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<APIResponse<CategoryDetailsResponse>>> GetById(int id)
        {
            CategoryDetailsResponse result = await _categoryService.GetByIdAsync(id);
            return Ok(APIResponse<CategoryDetailsResponse>.Ok(result));
        }

        [HttpGet("{id}/children")]
        public async Task<ActionResult<APIResponse<IReadOnlyList<CategoryDetailsResponse>>>> GetChildren(int id)
        {
            IReadOnlyList<CategoryDetailsResponse> result = await _categoryService.GetChildrenAsync(id);
            return Ok(APIResponse<IReadOnlyList<CategoryDetailsResponse>>.Ok(result));
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<APIResponse<CategoryDetailsResponse>>> Create([FromForm] CategoryRequest request)
        {
            CategoryDetailsResponse result = await _categoryService.CreateAsync(request);
            return CreatedAtAction(
                nameof(GetById),    // create location
                new {id = result.Id},
                APIResponse<CategoryDetailsResponse>.Ok(result, "Gender created successfully.") // response
                );
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<APIResponse<CategoryDetailsResponse>>> Update(
        int id,
        [FromForm] CategoryRequest request)
        {
            CategoryDetailsResponse result = await _categoryService.UpdateAsync(id, request);
            return Ok(APIResponse<CategoryDetailsResponse>.Ok(result));
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<APIResponse<string>>> Delete(int id)
        {
            await _categoryService.DeleteAsync(id);
            return Ok(APIResponse<string>.Ok("Category deleted successfully."));
        }


    }
}
