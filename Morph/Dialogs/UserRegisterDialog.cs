using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
using Telegram.Bot;
using Morph.Abstractions;
using Morph.Contracts.Identity;
using Morph.Domain.Abstractions.Services;

namespace Morph.Dialogs
{
    public class UserRegisterDialog: Dialog
    {
        private readonly IApplicationUserService _applicationUser;

        public override string Id => nameof(UserRegisterDialog);

        public UserRegisterDialog(ILogger<UserRegisterDialog> logger,
                                  IConversationStateService conversationState,
                                  IApplicationUserService applicationUser) : base(logger, conversationState)
        {
            _applicationUser = applicationUser;

            AddStep(GetName);
            AddStep(GetSurname);
            AddStep(GetPhoneNumber);
            AddStep(GetEmail);
            AddStep(GetCoordinates);
            AddStep(CreateUser);
        }

        public async Task GetName(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            Message message = update.Message;
            var chatId = message.Chat.Id;

            await client.SendTextMessageAsync(chatId, "Привіт! Як я можу до тебе звертатись");
        }

        public async Task GetSurname(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            cache.Add("Name", update.Message.Text);

            Message message = update.Message;
            var chatId = message.Chat.Id;

            await client.SendTextMessageAsync(chatId, "Призвіще");
        }

        public async Task GetPhoneNumber(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            cache.Add("Surname", update.Message.Text);

            Message message = update.Message;
            var chatId = message.Chat.Id;

            ReplyKeyboardMarkup keyboard = new ReplyKeyboardMarkup(new KeyboardButton("Поділитися номером телефону") { RequestContact = true })
            {
                OneTimeKeyboard = true
            };

            await client.SendTextMessageAsync(chatId, "Поділись з нами, будь ласка, номером телефону", parseMode: ParseMode.Html, replyMarkup: keyboard);
        }

        public async Task GetEmail(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            Message message = update.Message;
            var chatId = message.Chat.Id;

            if (message.Contact == null)
            {
                Retry = true;
                await client.SendTextMessageAsync(chatId, "Щоб поділитись контактом натисни кнопку \"Поділитися номером телефону\"");
            }
            else
            {
                cache.Add("Phone", update.Message.Contact.PhoneNumber);

                await client.SendTextMessageAsync(chatId, "Електронною адресою");
            }
        }

        public async Task GetCoordinates(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            Message message = update.Message;
            var chatId = message.Chat.Id;

            cache.Add("Email", update.Message.Text);

            ReplyKeyboardMarkup keyboard = new ReplyKeyboardMarkup(new KeyboardButton("Поділитися місцезнаходженням") { RequestLocation = true })
            {
                OneTimeKeyboard = true
            };

            await client.SendTextMessageAsync(chatId, "А також твоїм місцезнаходженням", replyMarkup: keyboard);

        }

        public async Task CreateUser(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            Message message = update.Message;
            var chatId = message.Chat.Id;

            if (message.Location == null)
            {
                Retry = true;
                await client.SendTextMessageAsync(chatId, "На жаль, твій поточний клієнт Telegram не вміє ділитись місцезнаходженням.\nБудь ласка, спробуй відповісти за допомогою додатку на твоєму мобільному.");
            }
            else
            {
                ApplicationUser user = new ApplicationUser
                {
                    TelegramId = message.From.Id,
                    Name = cache["Name"],
                    Surname = cache["Surname"],
                    Phone = cache["Phone"],
                    Email = cache["Email"],
                    Lon = message.Location.Longitude,
                    Lat = message.Location.Latitude
                };

                await _applicationUser.Add(user);

                await client.SendTextMessageAsync(chatId, "Дякуємо! Тепер пропоную розпочати знайомство з нашим сервісом!");

                await ctx.Begin(nameof(FacilityDialog), update);
            }
        }
    }
}
