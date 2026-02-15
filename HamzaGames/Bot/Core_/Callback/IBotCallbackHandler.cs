namespace HamzaGames.Bot.Core_.Callback;

public interface IBotCallbackHandler
{
    bool CanHandle(string callbackData);
    Task HandleAsync(BotContext context);
}