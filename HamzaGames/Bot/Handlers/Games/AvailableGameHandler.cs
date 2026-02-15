using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class AvailableGameHandler : IBotCallbackHandler
{
    private readonly GameBotService _gameService;

    public AvailableGameHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Available_Game";

    public async Task HandleAsync(BotContext context)
    {
        await _gameService.ListGameAndChooseOneToCharge(context.ChatId, context.BotClient);
    }
}