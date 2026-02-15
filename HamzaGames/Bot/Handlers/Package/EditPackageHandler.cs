using HamzaGames;
using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;

public class EditPackageHandler : IBotCallbackHandler
{
    private readonly PackageBotService _packageService;

    public EditPackageHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Edit_Package";

    public async Task HandleAsync(BotContext context)
    {
        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingEditPackage;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        await _packageService.Edit_Package(context.ChatId, context.BotClient);
    }
}