using AutoMapper;
using Core.Concretes.DTOs.Activities;
using Core.Concretes.DTOs.Auth;
using Core.Concretes.DTOs.Leads;
using Core.Concretes.Entities;

namespace Business
{
    public class Maps : Profile
    {
        public Maps()
        {
            CreateMap<RegisterDto, AppUser>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.EmailConfirmed, opt => opt.MapFrom(src => false));

            CreateMap<LeadCreateDto, Lead>();

            CreateMap<Lead, LeadListItemDto>()
                .ForMember(dest => dest.AssignedUserName, opt => opt.MapFrom(src => src.AssignedUser != null ? src.AssignedUser.FirstName + " " + src.AssignedUser.LastName : null))
                .ForMember(dest => dest.ConvertedCustomerId, opt => opt.MapFrom(src => src.ConvertedCustomer != null ? src.ConvertedCustomer.Id : null));

            CreateMap<Activity, ActivityListDto>()
                .ForMember(dest => dest.AssignedUserName, opt => opt.MapFrom(src => src.AssignedUser != null ? src.AssignedUser.FirstName + " " + src.AssignedUser.LastName : null));

            CreateMap<Lead, LeadDetailDto>()
                 .ForMember(dest => dest.AssignedUserName, opt => opt.MapFrom(src => src.AssignedUser != null ? src.AssignedUser.FirstName + " " + src.AssignedUser.LastName : null))
                 .ForMember(dest => dest.ConvertedCustomerId, opt => opt.MapFrom(src => src.ConvertedCustomer != null ? src.ConvertedCustomer.Id : null))
                 .ForMember(dest => dest.LastUpdatedAt, opt => opt.MapFrom(src => src.ConvertedAt ?? src.UpdatedAt ?? src.CreatedAt));

            CreateMap<LeadActivityCreateDto, Activity>();
        }
    }
}
