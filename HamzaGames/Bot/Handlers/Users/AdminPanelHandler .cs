using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGames.Services;
using HamzaGamesBot.Services;

namespace HamzaGames.Bot.Handlers.Admin;

public class AdminPanelHandler : IBotCallbackHandler
{
    private readonly UserService _UserService;

    public AdminPanelHandler(UserService userservice)
    {
        _UserService = userservice;
    }

    public bool CanHandle(string callbackData) => callbackData == "admin_panel";

    public async Task HandleAsync(BotContext context)
    {
        await _UserService.ShowAdminPanel(context.ChatId, context.BotClient);
    }
}