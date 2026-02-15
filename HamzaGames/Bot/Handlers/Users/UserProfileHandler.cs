using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGamesBot.Services;

namespace HamzaGames.Bot.Features.Users.Handlers;

public class UserProfileHandler : IBotCallbackHandler
{
    private readonly UserService _userService;

    public UserProfileHandler(UserService userService)
    {
        _userService = userService;
    }

    public bool CanHandle(string data) => data == "profile";

    public async Task HandleAsync(BotContext context)
    {
        await _userService.ShowUserProfileAsync(
            context.ChatId,
            context.TelegramUserId,
            context.BotClient
        );
    }
}