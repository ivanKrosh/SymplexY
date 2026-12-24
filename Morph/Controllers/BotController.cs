using Microsoft.AspNetCore.Mvc;
using Telegram.Bot;
using Telegram.Bot.Types;
using Morph.Dialogs;
using Morph.Helper;

namespace Morph.Controllers
{
    [ApiController]
    [Route("api/message/update")]
    public class BotController : ControllerBase
    {
        private readonly ITelegramBotClient _telegramBotClient;
        private readonly DialogContext _ctx;
        public BotController(ITelegramBotClient telegramBotClient, DialogContext ctx)
        {
            _telegramBotClient = telegramBotClient;
            _ctx = ctx;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Started");
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Update update)
        {
            if (update == null) return Ok();

           // _ctx.ConversationState = ("MainDialog", 2);
            if (_ctx.Responded)
            {
                await _ctx.Continue(update);
            }
            else
            {
                string dialog = string.Empty;

                if (update.Message != null) 
                {
                    CommandHelper.Dialogs.TryGetValue(update.Message?.Text, out dialog);
                }

                await _ctx.Begin(!string.IsNullOrEmpty(dialog) ? dialog : nameof(MainDialog), update);
            }

            return Ok();
        }
    }
}
