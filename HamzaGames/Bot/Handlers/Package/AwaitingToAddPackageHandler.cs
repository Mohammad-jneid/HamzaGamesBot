using HamzaGames;
using HamzaGames.Bot;

public class AwaitingToAddPackageHandler : IStateHandler
{
    private readonly PackageBotService _packageService;

    public AwaitingToAddPackageHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToAddPackage;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _packageService.AddPackage(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}