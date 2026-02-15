using HamzaGames;
using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;

public class DeletePackageHandler : IBotCallbackHandler
{
    private readonly PackageBotService _packageService;

    public DeletePackageHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Delete_Package";

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToDeletePacke;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _packageService.Delete_Package(context.ChatId, context.BotClient);
    }
}