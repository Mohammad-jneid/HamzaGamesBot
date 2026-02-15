using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGamesBot.Services;

namespace HamzaGames.Bot.Handlers.UserManagement;

public class UpdateToAdminHandler : IBotCallbackHandler
{
    private readonly UserService _userService;

    public UpdateToAdminHandler(UserService userService)
    {
        _userService = userService;
    }

    public bool CanHandle(string callbackData) => callbackData == "Update_To_admin";

    public async Task HandleAsync(BotContext context)
    {
        await _userService.UpdateToAdminAsync(context.ChatId, context.BotClient, context.TelegramUserId);
    }
}