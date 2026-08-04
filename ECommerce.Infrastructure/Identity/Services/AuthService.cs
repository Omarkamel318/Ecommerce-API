using ECommerce.Application;
using ECommerce.Application.DTOs.Requestes.Auth;
using ECommerce.Application.DTOs.Responses.Auth;
using ECommerce.Application.IServices.Auth;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Tokens;
using ECommerce.Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Identity.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<AuthService> _logger;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            UserManager<ApplicationUser> userManager, 
            ITokenService tokenService, 
            IUnitOfWork uow,
            IOptions<JwtSettings> options,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _uow = uow;
            _logger = logger;
            _jwtSettings = options.Value;
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password)) //short circut
                throw new BusinessException("Invalid Email or Password");

            return await BuildAuthResponseAsync(user);
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            if (await _userManager.FindByEmailAsync(request.Email) is not null)
                throw new BusinessException("Email Already Exist");
            ApplicationUser user = new ApplicationUser()
            {
                UserName = request.UserName,
                Email = request.Email

            };
            IdentityResult createdResult =await _userManager.CreateAsync(user, request.Password);
            if (!createdResult.Succeeded)
                throw new BusinessException($"Registration failed: {string.Join(',', createdResult.Errors.Select(e => e.Description))}");

            IdentityResult addRoleResult = await _userManager.AddToRoleAsync(user, "Customer");
            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                throw new BusinessException($"Fail to assign defult role to user: {string.Join(',', addRoleResult.Errors.Select(e => e.Description))}");
            }

            return await BuildAuthResponseAsync(user);
        }

        public Task ResetPasswordAsync(ResetPasswordRequest request)
        {
            throw new NotImplementedException();
        }

        public Task ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            throw new NotImplementedException();
        }


        public async Task<AuthResponse> RefreshTokenAsync(RefreshTokenRequest request)
        {
            RefreshToken? storedToken = await _uow.RefreshTokens.GetRefreshTokenAsync(request.RefreshToken);

            if(storedToken is null)
                throw new BusinessException("Invalid Refresh Token.");

            DateTime now = DateTime.UtcNow;

            if(storedToken.ExpireAt < now)
                throw new BusinessException("Refresh token has expired.");

            if (storedToken.IsRevoked)
                throw new BusinessException("Refresh token has been revoked.");

            if (storedToken.IsUsed)
            {
                await _uow.RefreshTokens.RevokeAllTokensForUser(storedToken.UserId);
                await _uow.SaveChangesAsync();
                _logger.LogWarning("Refresh token reuse detected for user {UserId}", storedToken.UserId);
                throw new BusinessException("Token reuse detected. Please log in again.");
            }

            ApplicationUser user = await _userManager.FindByIdAsync(storedToken.UserId.ToString())
                ?? throw new BusinessException("User is not exist.");


            return await BuildAuthResponseAsync(user, storedToken);
        }

        public async Task RevokeTokenAsync(RefreshTokenRequest request, string? currentUserId)
        {
            RefreshToken? refreshToken = await _uow.RefreshTokens.GetRefreshTokenAsync(request.RefreshToken);

            if (refreshToken is null || refreshToken.UserId != Convert.ToInt32(currentUserId))
                throw new BusinessException("Invalid Refresh Token");

            refreshToken.IsRevoked = true;

            await _uow.SaveChangesAsync();

        }

        private async Task<AuthResponse> BuildAuthResponseAsync(ApplicationUser user, RefreshToken? oldRefreshToken = null)
        {
            if (oldRefreshToken is not null)
                oldRefreshToken.IsUsed = true;

            IList<string> userRoles = await _userManager.GetRolesAsync(user);

            (string accessToken, DateTime expiration) = _tokenService.GenerateAccessToken(user.Id, user.Email, userRoles);


            RefreshToken refeshToken = new RefreshToken
            {
                UserId = user.Id,
                Token = _tokenService.GenerateRefreshToken(),
                CreatedAt = DateTime.UtcNow,
                ExpireAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays),
                IsRevoked = false,
                IsUsed = false
            };

            await _uow.RefreshTokens.AddAsync(refeshToken);
            await _uow.SaveChangesAsync();

            return new AuthResponse()
            {
                AccessToken = accessToken,
                ExpiresAt = expiration,
                RefreshToken = refeshToken.Token
            };
        }
    }
}
