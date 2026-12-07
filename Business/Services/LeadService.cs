using AutoMapper;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Leads;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Utils.Data.UnitOfWorks;
using Utils.Models;

namespace Business.Services
{
    public class LeadService : ILeadService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public LeadService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Reply> CreateAsync(LeadCreateDto leadCreateDto)
        {
            try
            {
                var lead = mapper.Map<Lead>(leadCreateDto);
                var repo = unitOfWork.GetRepository<Lead>();
                await repo.CreateAsync(lead);
                return await unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                return Reply.Fail(["Oluşturma sırasında bir sorun oluştu!", ex.Message]);
            }
        }

        public IEnumerable<LeadListItemDto> GetAll(ClaimsPrincipal user)
        {
            var repo = unitOfWork.GetRepository<Lead>();

            var query = repo.Query()
                            .Include("AssignedUser")
                            .Include("ConvertedCustomer");

            if (user.IsInRole("SalesPerson"))
            {
                var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                query = query.Where(l => l.AssignedUserId == userId || l.AssignedUserId == null);
            }

            var leads = query.AsEnumerable();
            return mapper.Map<IEnumerable<LeadListItemDto>>(leads);
        }

        public Task<Reply> ImportFromFileAsync(IFormFile file)
        {
            throw new NotImplementedException();
        }

        public async Task<Reply> PickLeadAsync(string leadId, ClaimsPrincipal user)
        {
            try
            {
                var repo = unitOfWork.GetRepository<Lead>();
                var lead = await repo.Query().FirstOrDefaultAsync(l => l.Id == leadId);
                if (lead != null)
                {
                    lead.AssignedUserId = user.FindFirstValue(ClaimTypes.NameIdentifier);
                    lead.UpdatedAt = DateTime.UtcNow;
                    repo.Update(lead);
                    return await unitOfWork.CommitAsync();
                }
                return Reply.Fail("Kaynak bulunamadı.");
            }
            catch (Exception ex)
            {
                return Reply.Fail(["Atama sırasında bir sorun oluştu!", ex.Message]);
            }
        }
    }
}
