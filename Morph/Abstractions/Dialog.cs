using System.Text.Json;
using Telegram.Bot.Types;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Morph.Dialogs;
using Morph.Helper;
using Morph.Contracts.Conversation;
using Morph.Domain.Abstractions.Services;
using Morph.Helpers;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace Morph.Abstractions
{
    public abstract class Dialog
    {
        private readonly ILogger _logger;
        private readonly IConversationStateService _conversationState;

        private List<Func<DialogContext, Update, ITelegramBotClient, Dictionary<string, string>, Task>> _steps;

        public abstract string Id { get; }

        public bool Retry { get; set; }

        public Dialog(ILogger logger, IConversationStateService conversationState)
        {
            _logger = logger;
            _conversationState = conversationState;
            _steps = new List<Func<DialogContext, Update, ITelegramBotClient, Dictionary<string, string>, Task>> ();
        }

        public void AddStep(params Func<DialogContext, Update, ITelegramBotClient, Dictionary<string, string>, Task>[] steps)
        {
            _steps.AddRange(steps);
        }

        public async Task End(long chatId)
        {
            await _conversationState.Delete(chatId, Id);
        }

        public async Task Execute(DialogContext ctx, Update update, ITelegramBotClient botClient, ConversationState state = null)
        {
            long chatId = ChatHelper.GetId(update);
            int step = state != null ? ++state.Step : 0;

            if (IsInterrupted(step, update))
            {
                await botClient.SendTextMessageAsync(chatId, "На жаль, я не можу виконувати декілька твоїх запитів одночасно. Будь ласка, надай мені відповідь на попереднє повідомлення.");
            }
            else
            {
                JsonSerializerOptions serializerOptions = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic)
                };

                try
                {
                    var activity = _steps.ElementAt(step);
                    Dictionary<string, string> cache = state != null ?
                        JsonSerializer.Deserialize<Dictionary<string, string>>(state.Cache, serializerOptions) :
                        new Dictionary<string, string>();

                    await activity.Invoke(ctx, update, botClient, cache);

                    if (!Retry)
                    {
                        if (step == _steps.Count - 1)
                        {
                            await _conversationState.Delete(chatId, Id);
                        }
                        else
                        {
                            ConversationState statePersistence = new ConversationState
                            {
                                Id = state == null ? 0 : state.Id,
                                DialogId = Id,
                                ChatId = state == null ? chatId : state.ChatId,
                                Step = step,
                                Cache = JsonSerializer.Serialize(cache, serializerOptions)
                            };

                            await _conversationState.Add(statePersistence);
                        }
                    }
                    else
                    {
                        Retry = false;
                    }
                }
                catch (Exception ex)
                {
                    await botClient.SendTextMessageAsync(chatId, "Вибач, але в нас виникла помилка. Будь ласка, спробуй ще раз.");
                    _logger.LogError(ex, $"Dialog {Id} execution error on {step} step.");
                }
            }
        }

        private bool IsInterrupted(int step, Update update)
        {
            return step > 0 && 
                   update.Type == UpdateType.Message && 
                   !string.IsNullOrEmpty(update.Message.Text) && 
                   CommandHelper.Dialogs.ContainsKey(update.Message.Text);
        }
    } 
}
