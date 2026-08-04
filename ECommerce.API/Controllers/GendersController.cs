using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Products;
using ECommerce.Application.DTOs.Responses.Products;
using ECommerce.Application.IServices.Products;
using ECommerce.Domain.Products;
using ECommerce.Infrastructure.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    public class GendersController : ControllerBase
    {
        private readonly IGenderService _genderService;

        public GendersController(IGenderService genderService)
        {
          _genderService = genderService;
        }

        [HttpGet]
        public async Task<ActionResult<APIResponse<IReadOnlyList<GenderResponse>>>> GetAllAsync()
        {
            IReadOnlyList<GenderResponse> genders = await _genderService.GetAllAsync();
            return Ok (APIResponse<IReadOnlyList<GenderResponse>>.Ok( genders));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<APIResponse<GenderResponse>>> GetAsync(int id)
        {
            try
            {
                GenderResponse gender =await _genderService.GetByIdAsync(id);
                return Ok (APIResponse<GenderResponse>.Ok(gender));

            }catch (Exception ex)
            {
                List<string> errors = new List<string>() {ex.Message};
                return BadRequest(APIResponse<GenderResponse>.Fail(errors));
            }

        }
        [HttpPost]
        public async Task<ActionResult<APIResponse<GenderResponse>>> CreateAsync(GenderRequest request)
        {
            GenderResponse gender = await _genderService.CreateAsync(request);
            return Ok(APIResponse<GenderResponse>.Ok(gender));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<APIResponse<string>>> DeleteAsync(int id)
        {
            try
            {
                await _genderService.DeleteAsync(id);
                return Ok(APIResponse<string>.Ok("Deleted successfully"));
            }
            catch (Exception ex)
            {
                List<string> errors = new List<string>() { ex.Message };
                return BadRequest(APIResponse<GenderResponse>.Fail(errors,"Wrong Id"));
            }
        }


    }
}
