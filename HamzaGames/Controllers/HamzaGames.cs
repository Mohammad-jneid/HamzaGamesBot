using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot.Core_.Messages;
using HamzaGamesBot;
using HamzaGamesData;
using Microsoft.AspNetCore.Authorization;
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
        private readonly IConfiguration _configuration;


        public BotController(ITelegramBotClient botClient, 
                             BotStateManager stateManager,
                             CallbackRouter callbackRouter,
                             MessageRouter messageRouter,
                             IConfiguration configuration)
        {
             
            _webhookSecret = configuration["TelegramBot:WebhookSecret"] ?? throw new InvalidOperationException("WebhookSecret.");
            _botClient = botClient;
            _stateManager = stateManager; 
            _configuration = configuration;
            _callbackRouter = callbackRouter;
            _messageRouter = messageRouter;  // Add this


        }

         
        [HttpGet("ping")]
        [AllowAnonymous]
        public IActionResult Ping()
        {   
                 return Ok("Server awake, but Bot not initialized");
            
        }

        [HttpPost("webhook")]

        public async Task<IActionResult> HandleUpdate([FromBody] Telegram.Bot.Types.Update update)
        {
             

            if (!Request.Headers.TryGetValue("X-Telegram-Bot-Api-Secret-Token",
         out var token) ||
     token != _webhookSecret)
            {
                return Unauthorized();
            }

            if (update == null)
            {
                return BadRequest();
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
                Update = update,
                GroupID = Convert.ToInt64(_configuration["AdminId"]),
                BotUserName = (_configuration["botUsername"]),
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