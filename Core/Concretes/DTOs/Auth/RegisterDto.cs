using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public class RegisterDto
    {
        [Display(Name = "İsminiz", Prompt = "İsminiz")]
        [Required(ErrorMessage = "İsim alanı zorunludur!")]
        public string FirstName { get; set; } = null!;

        [Display(Name = "Soyisminiz", Prompt = "Soyisminiz")]
        [Required(ErrorMessage = "Soyisim alanı zorunludur!")]
        public string LastName { get; set; } = null!;

        [Display(Name = "Eposta Adresi", Prompt = "ornek@sirket.com")]
        [EmailAddress]
        [Required(ErrorMessage = "Eposta adresi zorunludur!")]
        public string Email { get; set; } = null!;

        [Display(Name = "Parola", Prompt = "Parolanız")]
        [Required(ErrorMessage = "Parola zorunludur!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name = "Parola Onayı", Prompt = "Parolanızı Onaylayın")]
        [Required(ErrorMessage = "Parola Onayı zorunludur!")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor!")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
