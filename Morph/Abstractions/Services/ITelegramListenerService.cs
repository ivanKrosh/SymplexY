namespace Morph.Abstractions.Services
{
    public interface ITelegramListenerService
    {
        Task DoWorkAsync(CancellationToken stoppingToken);
    }
}
