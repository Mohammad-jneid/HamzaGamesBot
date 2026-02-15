using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGames.Services;

namespace HamzaGames.Bot.Handlers.Admin;

public class PackagesHandler : IBotCallbackHandler
{
    private readonly MenuService _menuService;

    public PackagesHandler(MenuService menuService)
    {
        _menuService = menuService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Packages";

    public async Task HandleAsync(BotContext context)
    {
        await context.StateManager.ClearAsync(context.TelegramUserId);
        await _menuService.PackageSettings(context.ChatId, context.BotClient);
    }
}