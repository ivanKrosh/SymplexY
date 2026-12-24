using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Morph.Helpers
{
    public static class ChatHelper
    {
        public static long GetId(Update update)
        {
            long chatId = 0;

            switch (update.Type)
            {
                case UpdateType.Message:
                    chatId = update.Message.From.Id;
                    break;
                case UpdateType.EditedMessage:
                    chatId = update.EditedMessage.From.Id;
                    break;
                case UpdateType.InlineQuery:
                    chatId = update.InlineQuery.From.Id;
                    break;
                case UpdateType.ChannelPost:
                    chatId = update.ChannelPost.From.Id;
                    break;
                case UpdateType.ChatJoinRequest:
                    chatId = update.ChatJoinRequest.From.Id;
                    break;
                case UpdateType.EditedChannelPost:
                    chatId = update.EditedChannelPost.From.Id;
                    break;
                case UpdateType.ChosenInlineResult:
                    chatId = update.ChosenInlineResult.From.Id;
                    break;
                case UpdateType.CallbackQuery:
                    chatId = update.CallbackQuery.From.Id;
                    break;
                case UpdateType.ShippingQuery:
                    chatId = update.ShippingQuery.From.Id;
                    break;
                case UpdateType.MyChatMember:
                    chatId = update.MyChatMember.From.Id;
                    break;
                case UpdateType.PreCheckoutQuery:
                    chatId = update.PreCheckoutQuery.From.Id;
                    break;
            }

            return chatId;
        }
    }
}
