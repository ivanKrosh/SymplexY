using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Morph.Domain.Abstractions;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;
using Telegram.Bot.Types;
using Telegram.Bot;

namespace Morph.Domain
{
    public class StartCommand
    {
        private string Name => @"/start";

        public bool Contains(Update update)
        {
            Message message = update.Message;

            if (message == null || message.Type != MessageType.Text)
                return false;

            return message.Text.Contains(Name);
        }

        public async Task Execute(Update update, ITelegramBotClient botClient)
        {
            Message message = update.Message;

            var chatId = message.Chat.Id;

            InlineKeyboardMarkup markup = new InlineKeyboardMarkup(new List<InlineKeyboardButton>
            {
                new InlineKeyboardButton("Чудово!")
                {
                    Url = "https://altstudy.com.ua",
                    CallbackData = "id",
                    
                    //WebApp = new WebAppInfo
                    //{
                        
                    //    Url = "https://revenkroz.github.io/telegram-web-app-bot-example/index.html"
                    //}
                },
                new InlineKeyboardButton("Не дуже")
                {
                    CallbackData= "id"
                }
            });


            var keyboard = new ReplyKeyboardMarkup(new KeyboardButton("Поділитися номером телефону") { RequestContact = true });

            await botClient.SendTextMessageAsync(chatId, "<b>Привіт! Давай знайомитись ! Будь ласка, залиш свій номер телефону.</b>",
                parseMode: ParseMode.Html, replyMarkup: markup);
        }
    }
}
