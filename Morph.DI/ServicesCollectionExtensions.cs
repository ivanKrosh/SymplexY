using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Morph.Contracts;
using Morph.DataAccess.Abstractions.Repositories;
using Morph.DataAccess.Repositories;
using Morph.Domain.Abstractions.Services;
using Morph.Domain.Services;

namespace Morph.DI
{
    public static class ServicesCollectionExtensions
    {
        public static IServiceCollection AddApp(this IServiceCollection services, IConfiguration configuration)
        {
            IConfigurationSection appSettings = configuration.GetSection("App");
            services.Configure<AppSettings>(options => appSettings.Bind(options));

            services.AddScoped<IConversationStateRepository, ConverstaionStateRepository>();
            services.AddScoped<IApplicationUserRepository, ApplicationUserRepository>();
            services.AddScoped<IFacilityTypeRepository, FacilityTypeRepository>();

            services.AddScoped<IConversationStateService, ConversationStateService>();
            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            services.AddScoped<IFacilityTypeService, FacilityTypeService>();

            return services;
        }
    }
}
