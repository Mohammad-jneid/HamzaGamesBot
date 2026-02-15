using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGames.Services;

namespace HamzaGames.Bot.Handlers.Admin;

public class DeleteGameHandler : IBotCallbackHandler
{
    private readonly GameBotService _gameService;

    public DeleteGameHandler(GameBotService gameService)
    {
        _gameService = gameService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Delete_Game";

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToDeleteGame;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _gameService.Delete_Game(context.ChatId, context.BotClient);
    }
}