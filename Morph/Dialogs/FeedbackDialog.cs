using Morph.Abstractions;
using Morph.Domain.Abstractions.Services;
using Telegram.Bot.Types;
using Telegram.Bot;
using Morph.Helpers;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Morph.Dialogs
{
    public class FeedbackDialog : Dialog
    {
        public FeedbackDialog(ILogger<FeedbackDialog> logger, IConversationStateService conversationState) : base(logger, conversationState)
        {
            AddStep(AskFeedback);
            AddStep(SaveFeedback);
        }

        public override string Id => nameof(FeedbackDialog);

        public async Task AskFeedback(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            long chatId = ChatHelper.GetId(update);

            await client.SendTextMessageAsync(chatId, $"Якщо ти скористався послугою, залиш, будь ласка, свій відгук. Якщо ж ні, то розкажи, що пішло не так");
        }

        public async Task SaveFeedback(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            long chatId = ChatHelper.GetId(update);

            ReplyKeyboardMarkup keyboard = new ReplyKeyboardMarkup(new KeyboardButton("Обрати послугу"));

            await client.SendTextMessageAsync(chatId, $"Дякую, чекаю на твої наступні завдання !", replyMarkup: keyboard);
        }
    }
}
