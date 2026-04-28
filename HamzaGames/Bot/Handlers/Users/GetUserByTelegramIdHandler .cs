using HamzaGames.Bot.Core_.Callback;
using Telegram.Bot;

namespace HamzaGames.Bot.Handlers;

public class GetUserByTelegramIdHandler : IBotCallbackHandler
{
    public bool CanHandle(string callbackData) => callbackData == "get_user_by_telegramid";

    public async Task HandleAsync(BotContext context)
    {

        var session = await context.StateManager.GetSessionAsync(context.TelegramUserId);
        session.CurrentState = UserState.AwaitingGetUserByID;
        await context.StateManager.SaveSessionAsync(context.TelegramUserId, session);
        await context.BotClient.SendMessage(context.ChatId,
            "Please type the Telegram ID you want to search for:");
    }
}