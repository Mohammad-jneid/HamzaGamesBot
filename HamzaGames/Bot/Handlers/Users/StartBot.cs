using HamzaGames.Bot;
using HamzaGames.Services;
using HamzaGamesBusiness;
using nerderies.TelegramBotApi.DTOS;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

public class StartBot : IMessageHandler
{
    private readonly MenuService _menuService;
    private readonly clsUsers _User;
    public StartBot(MenuService menuService, clsUsers users)
    {
        _User = users;
        _menuService = menuService;
    }

    public bool CanHandle(string messageText)
        => messageText?.Equals("/start", StringComparison.OrdinalIgnoreCase) ?? false;




    public async Task HandleAsync(BotContext context)
    {



        
            //await _menuService.ShowStartTheBotMenue(context.Message, context.BotClient);
    }
}