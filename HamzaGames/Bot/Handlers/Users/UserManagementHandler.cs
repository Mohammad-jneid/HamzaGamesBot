using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGamesBot.Services;

namespace HamzaGames.Bot.Handlers.UserManagement;

public class UserManagementHandler : IBotCallbackHandler
{
    private readonly UserService _userService;

    public UserManagementHandler(UserService userService)
    {
        _userService = userService;
    }

    public bool CanHandle(string callbackData) => callbackData == "user_management";

    public async Task HandleAsync(BotContext context)
    {
        await _userService.ShowUserManagementMenuAsync(context.ChatId, context.BotClient);
    }
}