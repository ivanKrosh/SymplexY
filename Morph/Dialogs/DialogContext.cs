using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Telegram.Bot.Types;
using Telegram.Bot;
using Morph.Abstractions;
using Morph.Contracts.Conversation;

namespace Morph.Dialogs
{
    public class DialogContext : Dictionary<string, Dialog>
    {
        public IEnumerable<ConversationState> ConversationState { get; set; }

        private readonly ITelegramBotClient _botClient;

        public DialogContext(ITelegramBotClient botClient)
        {
            _botClient = botClient;
        }

        public bool Responded => ConversationState.Any();

        public async Task Begin(string dialogName, Update update)
        {
            if (ContainsKey(dialogName))
            {
                await this[dialogName].Execute(this, update, _botClient);
            }
        }

        public async Task Continue(Update update)
        {
            if (ConversationState.Any())
            {
                var state = ConversationState.FirstOrDefault();
                await this[state.DialogId].Execute(this, update, _botClient, state);
            }
        }
    }
}
