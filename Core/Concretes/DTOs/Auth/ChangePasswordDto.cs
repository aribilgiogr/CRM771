using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public class ChangePasswordDto
    {
        [Display(Name = "Eski Parola", Prompt = "Eski Parolanız")]
        [Required(ErrorMessage = "Eski Parola zorunludur!")]
        [DataType(DataType.Password)]
        public string OldPassword { get; set; } = null!;

        [Display(Name = "Yeni Parola", Prompt = "Yeni Parolanız")]
        [Required(ErrorMessage = "Parola zorunludur!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [Display(Name = "Yeni Parola Onayı", Prompt = "Yeni Parolanızı Onaylayın")]
        [Required(ErrorMessage = "Parola Onayı zorunludur!")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor!")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
