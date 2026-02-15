using HamzaGames.Bot;
using HamzaGames.Services;
using HamzaGamesBot.Services;
using Telegram.Bot;

public class AwaitingToSendToAllUser : IStateHandler
{
    private readonly UserService _usersService;

    public AwaitingToSendToAllUser(UserService usersService)
    {
        _usersService = usersService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingToSendToAllUser;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        await _usersService.SendToAllUsers(context);
    }
}