using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot.Core_.Messages;
using HamzaGamesBot.Services;
using HamzaGamesData;
using Microsoft.AspNetCore.Mvc;
using System;
using Telegram.Bot;
using Telegram.Bot.Types;


namespace HamzaGames.Controllers
{

    [ApiController]
    [Route("api/bot")]
    public class BotController : ControllerBase
    {

        private readonly string _webhookSecret;

        public readonly ITelegramBotClient _botClient;
        private readonly BotStateManager _stateManager;
        private readonly CallbackRouter _callbackRouter;
        private readonly MessageRouter _messageRouter;


        public BotController(ITelegramBotClient botClient, 
                             BotStateManager stateManager,
                             CallbackRouter callbackRouter,
                             MessageRouter messageRouter,
                             IConfiguration configuration)
        {
            _webhookSecret = configuration["TelegramBot:WebhookSecret"] ?? throw new InvalidOperationException("WebhookSecret.");
            _botClient = botClient;
            clsGlobal.GroupID = Convert.ToInt64(configuration["AdminId"]);
            clsGlobal.botUsername = configuration["botUsername"];

            _stateManager = stateManager; 
            _callbackRouter = callbackRouter;
            _messageRouter = messageRouter;  // Add this


        }




        [HttpPost("webhook/{secret}")]
        public async Task<IActionResult> HandleUpdate([FromRoute] string secret, [FromBody] Telegram.Bot.Types.Update update)
        {
         
            // Add this to your Startup/Program.cs 
            if (update == null) return Ok();
 
     
            if (secret != _webhookSecret)
            { 
                return Unauthorized();
            }

           
            var context = new BotContext
                {
                    BotClient = _botClient,
                    StateManager = _stateManager,
                    ChatId = update.Message?.Chat.Id ?? update.CallbackQuery?.Message?.Chat.Id ?? 0,
                    TelegramUserId = update.Message?.From?.Id ?? update.CallbackQuery?.From?.Id ?? 0,
                    CallbackData = update.CallbackQuery?.Data,
                    MessageText = update.Message?.Text,
                    Message = update.Message ?? update.CallbackQuery?.Message,
                    Update = update
                };
             
          

            if (update.CallbackQuery != null)
   
            { 
                
                await _callbackRouter.RouteAsync(context);
            }

            else if (update.Message != null)
            {
               
                await _messageRouter.RouteAsync(context); 

            }

            return Ok();
              
        }

    }
} 