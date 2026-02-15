using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class SeeAllGamesHandler : IBotCallbackHandler
{
    private readonly GameBotService _gameService;

    public SeeAllGamesHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(string callbackData) => callbackData == "See_All_Games";

    public async Task HandleAsync(BotContext context)
    {
        // await context.StateManager.ClearAsync(context.TelegramUserId); // Optional
        await _gameService.See_All_Games(context.ChatId, context.BotClient);
    }
}