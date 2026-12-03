using AutoMapper;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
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

        public async Task<Reply> ChangePasswordAsync(ChangePasswordDto dto, ClaimsPrincipal user)
        {
            var appUser = await userManager.GetUserAsync(user);
            if (appUser == null)
            {
                return Reply.Fail("Kullanıcı bulunamadı.");
            }

            var result = await userManager.ChangePasswordAsync(appUser, dto.OldPassword, dto.Password);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(e => e.Description));
        }

        public Task<Reply> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<Reply> LoginAsync(LoginDto dto)
        {
            var result = await signInManager.PasswordSignInAsync(dto.Email, dto.Password, dto.RememberMe, false);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            else if (result.IsLockedOut)
            {
                return Reply.Fail("Hesabınız kilitlenmiştir. Lütfen daha sonra tekrar deneyiniz.");
            }
            else if (result.IsNotAllowed)
            {
                return Reply.Fail("Hesabınız aktif değildir. Lütfen hesabınızı doğrulayınız.");
            }
            else
            {
                return Reply.Fail("Geçersiz kullanıcı adı veya şifre.");
            }
        }

        public async Task<Reply> LogoutAsync()
        {
            try
            {
                await signInManager.SignOutAsync();
                return Reply.Success();
            }
            catch (Exception ex)
            {
                return Reply.Fail(ex.Message);
            }
        }

        public async Task<Reply> RegisterAsync(RegisterDto dto)
        {
            var user = mapper.Map<AppUser>(dto);
            var result = await userManager.CreateAsync(user, dto.Password);
            if (result.Succeeded)
            {
                // Yeni kayıt olan bütün hesaplar Satış Sorumlusu rolü ile atanır.
                await userManager.AddToRoleAsync(user, "SalesPerson");

                // Kayıt başarılı ise ilk girişi otomatik yapar, oturum kısa sürelidir.
                await signInManager.SignInAsync(user, isPersistent: false);

                // E-posta onayı için gerekli yapı buraya yazılacak.

                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(e => e.Description));
        }

        public Task<Reply> ResetPasswordAsync(ResetPasswordDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
