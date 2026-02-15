using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGamesBot.Services;

namespace HamzaGames.Bot.Handlers.UserManagement;

public class SeeAdminsHandler : IBotCallbackHandler
{
    private readonly UserService _userService;

    public SeeAdminsHandler(UserService userService)
    {
        _userService = userService;
    }

    public bool CanHandle(string callbackData) => callbackData == "see_admins";

    public async Task HandleAsync(BotContext context)
    {
        await _userService.SeeAdminAsync(context.ChatId, context.BotClient);
    }
}