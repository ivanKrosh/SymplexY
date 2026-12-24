using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Morph.Abstractions.Services;

namespace Morph.Services
{
    public sealed class ScopedBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        private const string ClassName = nameof(ScopedBackgroundService);

        public ScopedBackgroundService(IServiceScopeFactory scopeFactory) 
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await DoWorkAsync(stoppingToken);
        }

        private async Task DoWorkAsync(CancellationToken stoppingToken)
        {
            using (IServiceScope scope = _scopeFactory.CreateScope())
            {
                ITelegramListenerService service =
                    scope.ServiceProvider.GetRequiredService<ITelegramListenerService>();

                await service.DoWorkAsync(stoppingToken);
            }
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            await base.StopAsync(stoppingToken);
        }
    }
}
