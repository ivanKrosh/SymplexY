using Microsoft.Extensions.Options;
using Morph.Abstractions.Services;
using Morph.Contracts;
using Morph.Dialogs;
using Morph.Domain.Abstractions.Services;
using Morph.Helper;
using Morph.Helpers;
using System.Threading;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;

namespace Morph.Services
{
    public class TelegramListenerService : ITelegramListenerService
    {
        private readonly ILogger<TelegramListenerService> _logger;
        private readonly IHostEnvironment _environment;
        private readonly ITelegramBotClient _botClient;
        private readonly IConversationStateService _conversationStateService;
        private readonly DialogContext _dialogContext;
        private readonly AppSettings _appSettings;

        public TelegramListenerService(ILogger<TelegramListenerService> logger,
                                       IHostEnvironment environment,
                                       ITelegramBotClient botClient,
                                       IConversationStateService conversationStateService,
                                       DialogContext dialogContext,
                                       IOptions<AppSettings> settings)
        {
            _logger = logger;
            _environment = environment;
            _botClient = botClient;
            _conversationStateService = conversationStateService;
            _dialogContext = dialogContext;
            _appSettings = settings.Value;
        }

        public async Task DoWorkAsync(CancellationToken stoppingToken)
        {
            if (_environment.IsDevelopment())
            {
                await Task.Run(() =>
                {
                    ReceiverOptions receiverOptions = new ReceiverOptions
                    {
                        ThrowPendingUpdates = true
                    };

                    _botClient.StartReceiving(async (ITelegramBotClient botClient, Update update, CancellationToken cancellationToken) =>
                    {
                        long chatId = ChatHelper.GetId(update);

                        _dialogContext.ConversationState = await _conversationStateService.Get(chatId);
                        if (_dialogContext.Responded)
                        {
                            await _dialogContext.Continue(update);
                        }
                        else
                        {
                            string dialog = string.Empty;

                            if (update.Message != null)
                            {
                                CommandHelper.Dialogs.TryGetValue(update.Message?.Text ?? string.Empty, out dialog);
                            }

                            await _dialogContext.Begin(!string.IsNullOrEmpty(dialog) ? dialog : nameof(MainDialog), update);
                        }

                    },
                    (ITelegramBotClient botClient, Exception error, CancellationToken cancellationToken) => 
                    {
                        _logger.LogError(error, "Telegram listener error");
                    },
                    cancellationToken: stoppingToken);
                });
            }
            else
            {
                var webHook = $"{_appSettings.Url}/api/message/update";
                _botClient.SetWebhookAsync(webHook).Wait();
            }
        }
    }
}
