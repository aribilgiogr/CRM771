using AutoMapper;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Security.Claims;
using System.Text;
using Utils.Data.UnitOfWorks;
using Utils.Models;

namespace Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly IMapper mapper;
        private readonly IEmailSender emailSender;

        public AuthService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IMapper mapper, IEmailSender emailSender)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mapper = mapper;
            this.emailSender = emailSender;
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

        public async Task<Reply> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return Reply.Fail("Kullanıcı bulunamadı!");
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            // string direk url olarak gönderilmez, özel karakterler url olarak kullanılamaz. Bu sebeple dönüştürülür.
            var encodedBytes = Encoding.UTF8.GetBytes(token);
            var validToken = WebEncoders.Base64UrlEncode(encodedBytes);

            var message = $"Parolanızı yenilemek için <a href=\"https://localhost:7000/account/resetpassword?email={dto.Email}&token={validToken}\">tıklatın.</a>";
            try
            {
                await emailSender.SendEmailAsync(dto.Email, "Parola Yenileme", message);
                return Reply.Success();
            }
            catch (Exception ex)
            {
                return Reply.Fail(ex.Message);
            }
        }

        public async Task<UserProfileDto?> GetUserProfileAsync(ClaimsPrincipal user)
        {
            var appUser = await userManager.GetUserAsync(user);
            if (appUser != null)
            {
                if (user.Identity!.IsAuthenticated)
                {
                    var roles = await userManager.GetRolesAsync(appUser);
                    var userProfileDto = new UserProfileDto
                    {
                        UserName = appUser.UserName!,
                        Email = appUser.Email!,
                        FirstName = appUser.FirstName,
                        LastName = appUser.LastName,
                        Role = roles.FirstOrDefault() ?? string.Empty,
                        LastLoginAt = appUser.LastLoginAt,
                        IsDeleted = appUser.IsDeleted
                    };
                    return userProfileDto;
                }
            }
            return null;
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
                var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                var message = $"E-posta adresinizi doğrulamak için gerekli token: {token}";
                await emailSender.SendEmailAsync(dto.Email, "E-posta Doğrulama", message);

                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(e => e.Description));
        }

        public async Task<Reply> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                return Reply.Fail("Kullanıcı bulunamadı!");
            }

            var decodedBytes = WebEncoders.Base64UrlDecode(dto.Token);
            var originalToken = Encoding.UTF8.GetString(decodedBytes);
            var result = await userManager.ResetPasswordAsync(user, originalToken, dto.Password);
            if (result.Succeeded)
            {
                return Reply.Success();
            }
            return Reply.Fail(result.Errors.Select(err => err.Description));
        }
    }
}
