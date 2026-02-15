using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class SeeActiveGamesHandler : IBotCallbackHandler
{
    private readonly GameBotService _gameService;

    public SeeActiveGamesHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(string callbackData) => callbackData == "See_Active_Games";

    public async Task HandleAsync(BotContext context)
    {
        await context.StateManager.ClearAsync(context.TelegramUserId);
        await _gameService.See_Active_Games(context.ChatId, context.BotClient);
    }
}