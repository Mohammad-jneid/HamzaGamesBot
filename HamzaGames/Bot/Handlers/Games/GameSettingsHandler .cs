using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;

namespace HamzaGames.Bot.Handlers.Admin;

public class GameSettingsHandler : IBotCallbackHandler
{ 
    public bool CanHandle(string callbackData) => callbackData == "game_settings";

    private readonly MenuService _menuService;

    public GameSettingsHandler(MenuService menuService)
    {
        _menuService = menuService;
    }
    public async Task HandleAsync(BotContext context)
    { 

        await _menuService.ShowGameSettingsMenue(context.ChatId, context.BotClient);

    }
     
}