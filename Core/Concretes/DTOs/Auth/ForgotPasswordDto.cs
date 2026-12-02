using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public class ForgotPasswordDto
    {
        [Display(Name = "Eposta Adresi", Prompt = "Eposta Adresinizi Giriniz")]
        [EmailAddress]
        [Required(ErrorMessage = "Eposta adresi zorunludur!")]
        public string Email { get; set; } = null!;

        [Display(Name = "Eposta Adresi Onayı", Prompt = "Eposta Adresinizi Tekrar Giriniz")]
        [EmailAddress]
        [Required(ErrorMessage = "Eposta adresi onayı zorunludur!")]
        [Compare(nameof(Email), ErrorMessage = "Eposta adresleri eşleşmiyor!")]
        public string ConfirmEmail { get; set; } = null!;
    }
}
