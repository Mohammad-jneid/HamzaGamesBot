using HamzaGames;
using HamzaGames.Bot;

public class AwaitingEditPackageHandler : IStateHandler
{
    private readonly PackageBotService _packageService;

    public AwaitingEditPackageHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingEditPackage;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _packageService.EditPackage(context.ChatId, context.BotClient, messageText);
        await context.StateManager.ClearAsync(context.TelegramUserId);
    }
}