using HamzaGames;
using HamzaGames.Bot;

public class AwaitingToDeletePackageHandler : IStateHandler
{
    private readonly PackageBotService _packageService;

    public AwaitingToDeletePackageHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToDeletePacke;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _packageService.DeletePackage(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}