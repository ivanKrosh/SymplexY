using Telegram.Bot;
using Morph.Dialogs;

namespace Morph.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTelegramBot(this IServiceCollection serviceCollection,
            IConfiguration configuration, IWebHostEnvironment environment)
        {
            serviceCollection.AddScoped<MainDialog>();
            serviceCollection.AddScoped<UserRegisterDialog>();
            serviceCollection.AddScoped<FacilityDialog>();
            serviceCollection.AddScoped<EmergencyFacilityDialog>();
            serviceCollection.AddScoped<PlannedFacilityDialog>();
            serviceCollection.AddScoped<FeedbackDialog>();

            serviceCollection.AddScoped<ITelegramBotClient>(x => new TelegramBotClient(configuration["Token"]));
            serviceCollection.AddScoped(sp =>
            {
                ITelegramBotClient client = sp.GetService<ITelegramBotClient>();
                return new DialogContext(client)
                {
                    { nameof(MainDialog), sp.GetService<MainDialog>() },
                    { nameof(UserRegisterDialog), sp.GetService<UserRegisterDialog>() },
                    { nameof(FacilityDialog), sp.GetService<FacilityDialog>() },
                    { nameof(PlannedFacilityDialog), sp.GetService<PlannedFacilityDialog>() },
                    { nameof(EmergencyFacilityDialog), sp.GetService<EmergencyFacilityDialog>() },
                    { nameof(FeedbackDialog), sp.GetService<FeedbackDialog>() }
                    
                };
            });

            return serviceCollection;
        }
    }
}
