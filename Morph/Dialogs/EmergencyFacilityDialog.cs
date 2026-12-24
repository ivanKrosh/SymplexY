using Morph.Abstractions;
using Morph.Domain.Abstractions.Services;
using Morph.Helpers;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
using Telegram.Bot;

namespace Morph.Dialogs
{
    public class EmergencyFacilityDialog : Dialog
    {
        public EmergencyFacilityDialog(ILogger<EmergencyFacilityDialog> logger, IConversationStateService conversationState) : base(logger, conversationState)
        {
            AddStep(GetFacilities);
            AddStep(ShowContacts);
        }

        public override string Id => nameof(EmergencyFacilityDialog);

        public async Task GetFacilities(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            CallbackQuery query = update.CallbackQuery;
            long chatId = query.From.Id;

            InlineKeyboardMarkup inlineKeyboard = new InlineKeyboardMarkup(new List<InlineKeyboardButton>
            {
                new InlineKeyboardButton("Oбрати")
                {
                    CallbackData = "1"
                },
                new InlineKeyboardButton("Відміна")
                {
                    CallbackData = "Cancel"
                }
            });

            await client.SendPhotoAsync(chatId, InputFile.FromUri("https://evak-expert.com.ua/wp-content/uploads/2020/10/logo-evak-vert-1.webp"),
                caption: "<b>EVAK-EXPERT</b>\n" +
                "\U000023F1 Зможуть забрати авто за 15 хв.", parseMode: ParseMode.Html, replyMarkup: inlineKeyboard);
        }

        public async Task ShowContacts(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            long chatId = ChatHelper.GetId(update);

            InlineKeyboardMarkup inlineKeyboard = new InlineKeyboardMarkup(new List<InlineKeyboardButton>
            {
                new InlineKeyboardButton("Перейти на сайт")
                {
                    Url = "https://evak-expert.com.ua/evakuator-cherkasy/"
                },
                new InlineKeyboardButton("Зателефонувати")
                {
                    Url = "https://t.me/+380996300030"
                }
            });

            await client.SendTextMessageAsync(chatId, "Будь ласка, зв'яжись з компанією зручним для тебе способом", replyMarkup: inlineKeyboard, parseMode: ParseMode.Html);

            await ctx.Begin(nameof(FeedbackDialog), update);
        }
    }
}
