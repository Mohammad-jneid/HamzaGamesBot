using HamzaGames;
using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;

public class PackagesOfGameWithIDHandler : IBotCallbackHandler
{
    private readonly PackageBotService _packageService;

    public PackagesOfGameWithIDHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(string callbackData) =>
        callbackData?.StartsWith("PackagesOfGameWithID_") ?? false;

    public async Task HandleAsync(BotContext context)
    {
        string gameId = context.CallbackData.Replace("PackagesOfGameWithID_", "");
        await _packageService.PackagesByGameID(context.ChatId, context.BotClient, gameId, true);
    }
}