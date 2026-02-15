using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class AddGameHandler : IBotCallbackHandler
{
    private readonly GameBotService _gameService;

    public AddGameHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Add_Game";

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingAddGame;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _gameService.Add_Game(context.ChatId, context.BotClient);
    }
}