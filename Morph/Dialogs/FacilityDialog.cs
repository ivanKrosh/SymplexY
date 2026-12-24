using System.Text.Json;
using Morph.Abstractions;
using Morph.Domain.Abstractions.Services;
using Telegram.Bot.Types;
using Telegram.Bot;
using Morph.Contracts.Identity;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types.Enums;
using Morph.Helpers;
using Morph.Contracts.Service;

namespace Morph.Dialogs
{
    public class FacilityDialog : Dialog
    {
        private readonly IApplicationUserService _userService;
        private readonly IFacilityTypeService _facilityType;

        public FacilityDialog(ILogger<FacilityDialog> logger, 
                              IConversationStateService conversationState,
                              IApplicationUserService userService,
                              IFacilityTypeService facilityType) : base(logger, conversationState)
        {
            _userService = userService;
            _facilityType = facilityType;

            AddStep(SelectFacilityType);
            AddStep(GetFacilities);
        }

        public override string Id => nameof(FacilityDialog);

        public async Task SelectFacilityType(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            long chatId = ChatHelper.GetId(update);
            
            ApplicationUser user = await _userService.GetByTelegramId(chatId);
            InlineKeyboardMarkup markup = new InlineKeyboardMarkup(await GetFacilityTypeButtons(0));

            await client.SendTextMessageAsync(chatId, $"{user.Name}, чим я можу допомогти?", parseMode: ParseMode.Html, replyMarkup:markup);
        }

        public async Task GetFacilities(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            CallbackQuery query = update.CallbackQuery;
            string[] facilityData = query?.Data.Split(";");
            long chatId = query.From.Id;

            if(await ShowChildFacilities(chatId, client, int.Parse(facilityData[0])))
            {
                Retry = true;
            }
            else
            {
                switch ((EmergencyLevel)int.Parse(facilityData[1]))
                {
                    case EmergencyLevel.Low:
                        await ctx.Begin(nameof(PlannedFacilityDialog), update);
                        break;
                    case EmergencyLevel.High:
                    case EmergencyLevel.Critical:
                        await ctx.Begin(nameof(EmergencyFacilityDialog), update);
                        break;
                }
            }
        }

        private async Task<bool> ShowChildFacilities(long chatId, ITelegramBotClient client,  int parentId)
        {
            bool anyChild = false;
            IEnumerable<InlineKeyboardButton> buttons = await GetFacilityTypeButtons(parentId);

            if (buttons.Any())
            {
                anyChild = true;
                InlineKeyboardMarkup markup = new InlineKeyboardMarkup(buttons);
                await client.SendTextMessageAsync(chatId, $"Будь ласка, оберіть послугу", parseMode: ParseMode.Html, replyMarkup: markup);
            }

            return anyChild;
        }

        private async Task<IEnumerable<InlineKeyboardButton>> GetFacilityTypeButtons(int parentId)
        {
            List<InlineKeyboardButton> buttons = new List<InlineKeyboardButton>();
            IEnumerable<FacilityType> facilityTypes = await _facilityType.GetByParentId(parentId);

            foreach (var facilityType in facilityTypes)
            {
                buttons.Add(new InlineKeyboardButton(facilityType.Name)
                {
                    CallbackData = $"{facilityType.Id};{(int)facilityType.EmergencyLevel}",
                });
            }

            return buttons;
        }
    }
}
