using HamzaGames.Bot;
using HamzaGames.Services;

public class AwaitingToggleGameActiveHandler : IStateHandler
{
    private readonly GameBotService _gameService;

    public AwaitingToggleGameActiveHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToggleGameActive;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _gameService.ToggleGameActive(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}