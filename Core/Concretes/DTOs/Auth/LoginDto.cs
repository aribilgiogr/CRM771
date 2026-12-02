using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public class LoginDto
    {
        [Display(Name = "Eposta Adresi", Prompt = "ornek@sirket.com")]
        [EmailAddress]
        [Required(ErrorMessage = "Eposta adresi zorunludur!")]
        public string Email { get; set; } = null!;

        [Display(Name = "Parola", Prompt = "Parolanız")]
        [Required(ErrorMessage ="Parola zorunludur!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name ="Beni Hatırla")]
        public bool RememberMe { get; set; }
    }
}
