using HamzaGames;
using HamzaGames.Bot;
using HamzaGames.Bot;

public class AwaitingToGetPackagesByGameIDHandler : IStateHandler
{
    private readonly PackageBotService _packageService;

    public AwaitingToGetPackagesByGameIDHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToGetPackagesByGameID;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _packageService.PackagesByGameID(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}