using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Utils.Data.Repositories;
using Utils.Data.UnitOfWorks;
using Utils.Models;
using Utils.Services;

namespace Utils.Extensions
{
    // IOC (Inversion of Control): Daha önce ServiceCollectionExtension adıyla yaptımız hizmetleri bağlayan uzantıyı buraya yazacağız.
    public static class IOC
    {
        public static IServiceCollection AddUnitOfWork<TContext>(this IServiceCollection services) where TContext : DbContext
        {
            services.AddScoped<IUnitOfWork, UnitOfWork<TContext>>();

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            return services;
        }

        public static IServiceCollection AddSmtpEmailSender(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SECTION_NAME));
            services.AddTransient<IEmailSender, EmailSender>();
            return services;
        }
    }
}
