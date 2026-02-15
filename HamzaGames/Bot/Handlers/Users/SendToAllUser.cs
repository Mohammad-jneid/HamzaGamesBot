using HamzaGames.Bot.Core_.Callback;
using HamzaGames.Bot;
using HamzaGamesBot.Services;
using Telegram.Bot;

namespace HamzaGames.Bot.Handlers.UserManagement;

public class SendToAllUser : IBotCallbackHandler
{
    private readonly UserService _userService;

    public SendToAllUser(UserService userService)
    {
        _userService = userService;
    }

    public bool CanHandle(string callbackData) => callbackData == "SendToAllUser";

    public async Task HandleAsync(BotContext context)
    {

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingToSendToAllUser;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);

        context.BotClient?.SendMessage(
            chatId: context.ChatId,
            text: "Please enter the message you want to send to all users."
        );
    }
}