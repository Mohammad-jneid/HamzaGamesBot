using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGames.Services;

namespace HamzaGames.Bot.Handlers.Admin;

public class LastTransactionHandler : IBotCallbackHandler
{
    private readonly MenuService _menuService;

    public LastTransactionHandler(MenuService menuService)
    {
        _menuService = menuService;
    }

    public bool CanHandle(string callbackData) => callbackData == "LastTransaction";

    public async Task HandleAsync(BotContext context)
    {
        await _menuService.ChooseHowManyDaysToListLastTransactions(context.ChatId, context.BotClient);
    }
}