using Business.Services;
using Core.Abstracts.IServices;
using Core.Concretes.Entities;
using Data.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Utils.Data.UnitOfWorks;
using Utils.Extensions;

namespace Business.Middlewares
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options => options.UseSqlite(configuration.GetConnectionString("app")));

            services.AddIdentity<AppUser, AppUserRole>()
                    .AddEntityFrameworkStores<AppDbContext>()
                    .AddDefaultTokenProviders();

            services.AddUnitOfWork<AppDbContext>();
            services.AddSmtpEmailSender(configuration);

            services.AddAutoMapper(cfg => cfg.AddProfile<Maps>());

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ILeadService, LeadService>();

            return services;
        }
    }
}
