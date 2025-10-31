using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FCADHACK
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistance(this IServiceCollection services)
        {
            services.AddDbContext<FCADHACKDbContext>();
            services.AddScoped<IFCADHACKDbContext>(provider => provider.GetService<FCADHACKDbContext>());
            return services;
        }
    }
}
