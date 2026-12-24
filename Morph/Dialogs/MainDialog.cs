using Morph.Abstractions;
using Morph.Contracts.Identity;
using Morph.Domain.Abstractions.Services;
using Morph.Helpers;
using System.Runtime.InteropServices;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Morph.Dialogs
{
    public class MainDialog: Dialog
    {
        private readonly IApplicationUserService _applicationUser;

        public override string Id => nameof(MainDialog);

        public MainDialog(ILogger<MainDialog> logger, 
                          IConversationStateService conversationState,
                          IApplicationUserService applicationUser) : base(logger, conversationState) 
        {
            _applicationUser = applicationUser;

            AddStep(InitializeConversation);
        }

        public async Task InitializeConversation(DialogContext ctx, Update update, ITelegramBotClient client, Dictionary<string, string> cache)
        {
            long chatId = ChatHelper.GetId(update);

            ApplicationUser user = await _applicationUser.GetByTelegramId(chatId);
            if(user == null)
            {
                await ctx.Begin(nameof(UserRegisterDialog), update);
            }
            else
            {
                await ctx.Begin(nameof(FacilityDialog), update);
            }
        }
    }
}
