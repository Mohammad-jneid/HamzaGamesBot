using HamzaGames.Bot;
using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingAddGameHandler : IStateHandler
{
    private readonly GameBotService _gameService;

    public AwaitingAddGameHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingAddGame;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _gameService.AddGame(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}