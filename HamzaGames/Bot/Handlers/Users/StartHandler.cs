using HamzaGames.Bot;
using HamzaGamesBot.Services;

namespace HamzaGames.Bot.Handlers.Messages;

public class StartHandler : IMessageHandler
{
    private readonly UserService _userService;

    public StartHandler(UserService userService)
    {
        _userService = userService;
    }

    public bool CanHandle(string messageText)
        => messageText?.StartsWith("/start", StringComparison.OrdinalIgnoreCase) ?? false;

    public async Task HandleAsync(BotContext context)
    {
        await _userService.ShowStartMenuAsync(context.Message, context.BotClient);
    }
}