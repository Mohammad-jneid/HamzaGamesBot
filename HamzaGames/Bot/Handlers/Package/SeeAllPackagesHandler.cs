using HamzaGames;
using HamzaGames.Bot;
using HamzaGames.Bot.Core_.Callback;

public class SeeAllPackagesHandler : IBotCallbackHandler
{
    private readonly PackageBotService _packageService;

    public SeeAllPackagesHandler(PackageBotService packageService)
    {
        _packageService = packageService;
    }

    public bool CanHandle(string callbackData) => callbackData == "See_All_Packages";

    public async Task HandleAsync(BotContext context)
    {
        await _packageService.See_All_Packages(context.ChatId, context.BotClient);
    }
}