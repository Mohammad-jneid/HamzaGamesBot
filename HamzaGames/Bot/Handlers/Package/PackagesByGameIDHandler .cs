using HamzaGames;
using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;

public class PackagesByGameIDHandler : IBotCallbackHandler
{
    private readonly PackageBotService _packageService;

    public PackagesByGameIDHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Packages_By_GameID";

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToGetPackagesByGameID;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _packageService.Packages_By_GameID(context.ChatId, context.BotClient);
    }
}