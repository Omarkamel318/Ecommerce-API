using ECommerce.Application.Common_Responses;
using ECommerce.Application.DTOs.Requestes.Auth;
using ECommerce.Application.DTOs.Responses.Auth;
using ECommerce.Application.IServices.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<APIResponse<AuthResponse>>> Login(LoginRequest request)
        {
            AuthResponse result = await _authService.LoginAsync(request);

            return Ok(APIResponse<AuthResponse>.Ok(result));
        }

        [HttpPost("register")]
        public async Task<ActionResult<APIResponse<AuthResponse>>> Register(RegisterRequest request)
        {
            var result = await _authService.RegisterAsync(request);
            return Ok(APIResponse<AuthResponse>.Ok(result, "Registered successfully."));
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<APIResponse<AuthResponse>>> Refresh(RefreshTokenRequest request)
        {
            AuthResponse result = await _authService.RefreshTokenAsync(request);
            return Ok(APIResponse<AuthResponse>.Ok(result, "Token refreshed successfully."));
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<ActionResult<APIResponse<string>>> Logout(RefreshTokenRequest request)
        {
            string? currenUserId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
            await _authService.RevokeTokenAsync(request,currenUserId);
            return Ok(APIResponse<string>.Ok("Logged out successfully."));
        }
    }
}
