using System.Text.Json;
using Morph.Abstractions;
using Morph.Domain.Abstractions.Services;
using Telegram.Bot.Types;
using Telegram.Bot;
using Morph.Contracts.Service;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Enums;
using Morph.Helpers;

namespace Morph.Dialogs
{
    public class PlannedFacilityDialog : Dialog
    {
        public PlannedFacilityDialog(ILogger<PlannedFacilityDialog> logger, IConversationStateService conversationState) : base(logger, conversationState)
        {
            AddStep(GetCompanies);
            AddStep(GetServices);
            AddStep(ShowContacts);
        }

        public override string Id => nameof(PlannedFacilityDialog);

        public async Task GetCompanies(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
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

            await client.SendPhotoAsync(chatId, InputFile.FromUri("https://top20.ua/media-resize/company_large/smart-clean-uborka-i-himchistka-398081.jpeg?timestamp=1576851379"),
                caption: "<b>SMART CLEAN</b>\nХічістка-пральня " +
                "«Smart Clean» («Смарт Клин») надає послуги з прання верхнього одягу, ковдр, пледів, килимових покриттів, а також по хімчистки м'яких меблів, матраців і колясок.\n\n" +
                "\U000023F1 5хв. від вас", parseMode: ParseMode.Html, replyMarkup: inlineKeyboard);
        }

        public async Task GetServices(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            CallbackQuery query = update.CallbackQuery;
            long chatId = query.From.Id;

            ReplyKeyboardMarkup keyboard = new ReplyKeyboardMarkup(new List<KeyboardButton> 
            {
                new KeyboardButton("\U0001F97C Чистка курток")
                {
                    
                },
                new KeyboardButton("\U0001F9FC Чистка колясок")
            })
            {
                OneTimeKeyboard = true
            };

            await client.SendTextMessageAsync(chatId, "Що саме бажаєте залишити?", replyMarkup: keyboard,  parseMode: ParseMode.Html);
        }

        public async Task ShowContacts(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            long chatId = ChatHelper.GetId(update);

            InlineKeyboardMarkup inlineKeyboard = new InlineKeyboardMarkup(new List<InlineKeyboardButton>
            {
                new InlineKeyboardButton("Перейти на сайт")
                {
                    Url = "https://top20.ua/ck/dim-i-pobut/pralni-himchistki/smart-clean-uborka-i-himchistka.html"
                },
                new InlineKeyboardButton("Зателефонувати")
                {
                    Url = "https://t.me/+380933560812"
                }
            });

            await client.SendTextMessageAsync(chatId, "Будь ласка, зв'яжись з компанією зручним для тебе способом", replyMarkup: inlineKeyboard, parseMode: ParseMode.Html);

            await ctx.Begin(nameof(FeedbackDialog), update);
        }
    }
}
