using AutoMapper;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business
{
    public class Maps : Profile
    {
        public Maps()
        {
            CreateMap<RegisterDto, AppUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false));
        }
    }
}
