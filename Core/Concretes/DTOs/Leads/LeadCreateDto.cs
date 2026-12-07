using Core.Concretes.Entities;
using Core.Concretes.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.Concretes.DTOs.Leads
{
    // ../../Entities/Lead.cs
    public class LeadCreateDto
    {
        [Required, Display(Name = "Kaynak Adı", Prompt = "Kaynak Adı Giriniz")]
        public string Name { get; set; } = null!;

        [Required, Display(Name = "E-posta", Prompt = "E-posta Giriniz")]
        public string Email { get; set; } = null!;

        [Required, Display(Name = "Telefon Numarası", Prompt = "Telefon Numarası Giriniz"), DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; } = null!;

        [Display(Name = "Notlar", Prompt = "Notlar"), DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        [Required, Display(Name = "Kaynak", Prompt = "Kaynak Seçiniz")]
        public LeadSource Source { get; set; }
    }
}
