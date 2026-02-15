using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingEditGameHandler : IStateHandler
{
    private readonly GameBotService _gameService;

    public AwaitingEditGameHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingEditGame;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _gameService.EditGame(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}