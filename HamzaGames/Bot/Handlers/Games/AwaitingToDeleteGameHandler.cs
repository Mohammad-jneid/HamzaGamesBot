using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingToDeleteGameHandler : IStateHandler
{
    private readonly GameBotService _gameService;

    public AwaitingToDeleteGameHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToDeleteGame;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _gameService.DeleteGame(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}