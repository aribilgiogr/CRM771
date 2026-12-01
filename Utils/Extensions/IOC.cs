using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Utils.Data.Repositories;
using Utils.Data.UnitOfWorks;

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
    }
}
