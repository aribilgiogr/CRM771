using AutoMapper;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using Utils.Data.UnitOfWorks;
using Utils.Models;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IMapper mapper;

        public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IMapper mapper)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mapper = mapper;
        }

        public Task<Reply> ChangePasswordAsync(ChangePasswordDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Reply> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Reply> LoginAsync(LoginDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Reply> LogoutAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Reply> RegisterAsync(RegisterDto dto)
        {
            throw new NotImplementedException();
        }

        public Task<Reply> ResetPasswordAsync(ResetPasswordDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
