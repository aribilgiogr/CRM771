using AutoMapper;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs.Activities;
using Core.Concretes.DTOs.Leads;
using Core.Concretes.Entities;
using Core.Concretes.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using Utils.Data.UnitOfWorks;
using Utils.Helpers;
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

        public async Task<Reply> AddActivityAsync(LeadActivityCreateDto activity)
        {
            var leadRepo = unitOfWork.GetRepository<Lead>();
            var lead = await leadRepo.Query().FirstOrDefaultAsync(x => x.Id == activity.RelatedLeadId);
            if (lead != null)
            {
                var leadActivity = mapper.Map<Activity>(activity);
                var repo = unitOfWork.GetRepository<Activity>();
                await repo.CreateAsync(leadActivity);

                lead.Status = activity.Type switch
                {
                    ActivityType.Call => LeadStatus.Contacted,
                    ActivityType.Email => LeadStatus.Contacted,
                    ActivityType.Meeting => LeadStatus.Negotiation,
                    ActivityType.Task => LeadStatus.Negotiation,
                    ActivityType.Note => LeadStatus.Negotiation,
                    ActivityType.Demo => LeadStatus.Negotiation,
                    ActivityType.FollowUpCall => LeadStatus.Negotiation,
                    _ => lead.Status
                };

                lead.UpdatedAt = DateTime.UtcNow;
                return await unitOfWork.CommitAsync();
            }
            return Reply.Fail("Kaynak veri bulunamadı!");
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

        public async Task<LeadDetailDto?> GetLeadByIdAsync(string leadId)
        {
            var repo = unitOfWork.GetRepository<Lead>();
            var lead = await repo.Query()
                                 .Include(l => l.AssignedUser)
                                 .Include(l => l.Activities)
                                 .ThenInclude(l => l.AssignedUser)
                                 .FirstOrDefaultAsync();

            if (lead != null)
            {
                return mapper.Map<LeadDetailDto>(lead);
            }
            return null;
        }

        public async Task<Reply> ImportFromFileAsync(IFormFile file)
        {
            try
            {
                using var stream = file.OpenReadStream();
                string ext = Path.GetExtension(file.FileName).ToLower();
                var result = ext switch
                {
                    ".csv" => await DataImporters.FromCsvAsync<LeadCreateDto>(stream),
                    ".xlsx" => await DataImporters.FromExcelAsync<LeadCreateDto>(stream),
                    ".json" => await DataImporters.FromJsonArrayAsync<LeadCreateDto>(stream),
                    _ => ReplyWithData<IEnumerable<LeadCreateDto>>.Fail("Desteklenmeyen dosya formatı!")
                };

                if (result.IsSuccess)
                {
                    var importedLeads = mapper.Map<IEnumerable<Lead>>(result.Data);
                    var repo = unitOfWork.GetRepository<Lead>();
                    await repo.CreateAsync(importedLeads);
                    return await unitOfWork.CommitAsync();
                }
                return Reply.Fail(result.Errors ?? []);
            }
            catch (Exception ex)
            {
                return Reply.Fail(["Dosyadan aktarma başarısız!", ex.Message]);
            }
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
