using HamzaGames.Bot;
using HamzaGames.Services;
using HamzaGamesBot.Services;
using Telegram.Bot;

public class AwaitingGetUserByIDHandler : IStateHandler
{
    private readonly UserService _usersService;

    public AwaitingGetUserByIDHandler(UserService usersService)
    {
        _usersService = usersService;
    }

    public bool CanHandle(UserState state) => state == UserState.AwaitingGetUserByID;

    public async Task HandleAsync(BotContext context, UserSession session, string messageText)
    {
        if (long.TryParse(messageText, out long searchedId))
        {
            await _usersService.Get_UserByTelegramID(context.ChatId, context.BotClient, searchedId);
            await context.StateManager.ClearAsync(context.TelegramUserId);
        }
        else
        {
            await context.BotClient.SendMessage(context.ChatId, "❌ That's not a valid ID. Please send a number.");
        }
    }
}