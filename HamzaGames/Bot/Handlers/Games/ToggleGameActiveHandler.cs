using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class ToggleGameActiveHandler : IBotCallbackHandler
{
    private readonly GameBotService _gameService;

    public ToggleGameActiveHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Toggle_Game_Active";

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToggleGameActive;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _gameService.Toggle_Game_Active(context.ChatId, context.BotClient);
    }
}