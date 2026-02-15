using HamzaGames.Bot;
using HamzaGames.Services;

public class StartHandler : IMessageHandler
{
    private readonly MenuService _menuService;

    public StartHandler(MenuService menuService)
    {
        _menuService = menuService;
    }

    public bool CanHandle(string messageText)
        => messageText?.Equals("/start", StringComparison.OrdinalIgnoreCase) ?? false;

    public async Task HandleAsync(BotContext context)
    {
        await context.StateManager.ClearAsync(context.TelegramUserId);
        await _menuService.ShowStartTheBotMenue(context.Message, context.BotClient);
    }
}