using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Services;

public class EditGameHandler : IBotCallbackHandler
{
    private readonly GameBotService _gameService;

    public EditGameHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Edit_Game";

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingEditGame;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _gameService.Edit_Game(context.ChatId, context.BotClient);
    }
}