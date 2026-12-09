using Core.Concretes.DTOs.Activities;
using Core.Concretes.DTOs.Leads;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Utils.Models;

namespace Core.Abstracts.IServices
{
    public interface ILeadService
    {
        IEnumerable<LeadListItemDto> GetAll(ClaimsPrincipal user);
        Task<Reply> CreateAsync(LeadCreateDto leadCreateDto);
        Task<Reply> ImportFromFileAsync(IFormFile file);
        Task<Reply> PickLeadAsync(string leadId, ClaimsPrincipal user);
        Task<Reply> AddActivityAsync(LeadActivityCreateDto activity);
        Task<LeadDetailDto?> GetLeadByIdAsync(string leadId);
    }
}
