using Core.Concretes.DTOs.Auth;
using System.Security.Claims;
using Utils.Models;

namespace Core.Abstracts.IServices
{
    public interface IAuthService
    {
        Task<UserProfileDto?> GetUserProfileAsync(ClaimsPrincipal user);
        Task<Reply> LoginAsync(LoginDto dto);
        Task<Reply> RegisterAsync(RegisterDto dto);
        Task<Reply> LogoutAsync();
        Task<Reply> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<Reply> ResetPasswordAsync(ResetPasswordDto dto);
        Task<Reply> ChangePasswordAsync(ChangePasswordDto dto, ClaimsPrincipal user);
    }
}
