using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGamesBot.Services;

namespace HamzaGames.Bot.Handlers.UserManagement;

public class SeeUsersHandler : IBotCallbackHandler
{
    private readonly UserService _userService;

    public SeeUsersHandler(UserService userService)
    {
        _userService = userService;
    }

    public bool CanHandle(string callbackData) => callbackData == "see_users";

    public async Task HandleAsync(BotContext context)
    {
        await _userService.SeeUsersAsync(context.ChatId, context.BotClient);
    }
}